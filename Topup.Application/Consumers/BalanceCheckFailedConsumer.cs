using MassTransit;
using Microsoft.Extensions.Logging;
using Topup.Application.Interfaces.Topup.Domain.Interfaces;
using Topup.Domain.Enums;
using Topup.Domain.Interface.Topup.Domain.Interfaces;
using Topup.Infrastructure;


namespace Topup.Application.Consumers;

public class BalanceCheckFailedConsumer : IConsumer<BalanceCheckFailedEvent>
{
    private readonly ISwitchServiceAgent _switchAgent;
    private readonly TransactionStore _transactionStore;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILogger<BalanceCheckFailedConsumer> _logger;

    public BalanceCheckFailedConsumer(
        ISwitchServiceAgent switchAgent,
        TransactionStore transactionStore,
        IIdempotencyService idempotencyService,
        ILogger<BalanceCheckFailedConsumer> logger)
    {
        _switchAgent = switchAgent;
        _transactionStore = transactionStore;
        _idempotencyService = idempotencyService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BalanceCheckFailedEvent> context)
    {
        var message = context.Message;

        _logger.LogWarning("BalanceCheckFailedConsumer received for TransactionId={TransactionId}, Reason={Reason}",
            message.TransactionId, message.Reason);

        var transaction = _transactionStore.GetById(message.TransactionId);

        if (transaction == null)
        {
            _logger.LogError("Transaction {TransactionId} not found", message.TransactionId);
            return;
        }

        // فقط اگر تراکنش در وضعیت Authorized باشد و نیاز به برگشت داشته باشد
        if (transaction.State != TransactionState.Authorized && transaction.State != TransactionState.Failed_NeedReversal)
        {
            _logger.LogWarning("Transaction {TransactionId} is in state {State}, cannot reverse",
                message.TransactionId, transaction.State);
            return;
        }

        // ارسال اصلاحیه به سوئیچ (نه مستقیم به شاپرک)
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            var reversalResult = await _switchAgent.SendReversalAsync(new ReversalRequest
            {
                SwitchTransactionId = transaction.SwitchTransactionId,
                Reason = message.Reason
            });

            if (reversalResult.IsSuccess)
            {
                transaction.SetReversed();
                _transactionStore.Update(transaction);
                _logger.LogInformation("Reversal successful for transaction {TransactionId}", message.TransactionId);
                return;
            }

            _logger.LogError("Reversal attempt {Attempt} failed: {Error}", attempt, reversalResult.ErrorMessage);

            if (attempt == 3)
            {
                transaction.State = TransactionState.DeadLetter;
                transaction.LastError = $"Reversal failed: {reversalResult.ErrorMessage}";
                _transactionStore.Update(transaction);

                await _idempotencyService.SaveToDeadLetter(
                    message.TransactionId,
                    "Reversal failed after retries",
                    $"Error: {reversalResult.ErrorMessage}, Reason: {message.Reason}");
            }
            else
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
            }
        }
    }
}


