

namespace Topup.Application.Consumers;

    using global::Topup.Agent.Models.BuyBalance;
    using global::Topup.Application.Interfaces;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class CheckBalanceConsumer : IConsumer<BuyBalanceRequestMessage>
    {
        private readonly ILogger<CheckBalanceConsumer> _logger;
        private readonly IShaparakServiceAgent _shaparakService;
        private readonly IHamrahServiceAgent _hamrahService;

        public CheckBalanceConsumer(
            ILogger<CheckBalanceConsumer> logger,
            IShaparakServiceAgent shaparakService,
            IHamrahServiceAgent hamrahService)
        {
            _logger = logger;
            _shaparakService = shaparakService;
            _hamrahService = hamrahService;
        }

        public async Task Consume(ConsumeContext<BuyBalanceRequestMessage> context)
        {
            var message = context.Message;

            _logger.LogInformation("📥 CheckBalanceConsumer received message: CorrelationId={CorrelationId}, Mobile={Mobile}, Amount={Amount}, TransactionId={TransactionId}",
                message.CorrelationId,
                message.Mobile,
                message.Amount,
                message.TransactionId);

            try
            {
              
                var chargeResult = await _hamrahService.CheckIsChargedMobileAsync(
                    message.Mobile,
                    message.Amount,
                    message.TransactionId);

                if (chargeResult.IsSuccess)
                {
                    //send to shaparak confirm
                    _logger.LogInformation("✅ Successfully charged {Mobile} with amount {Amount}",
                        message.Mobile,
                        message.Amount);
                      _shaparakService.ConfirmCharegedAsync(message.TransactionId);
                    await context.Publish(new BalanceCheckCompletedEvent
                    {
                        CorrelationId = message.CorrelationId,
                        TransactionId = message.TransactionId,
                        IsSuccess = true
                    });
                }
                else
                {
                    _logger.LogError("❌ Failed to charge {Mobile}: {Reason}",
                        message.Mobile,
                        chargeResult.Message);

                    await context.Publish(new BalanceCheckFailedEvent
                    {
                        CorrelationId = message.CorrelationId,
                        TransactionId = message.TransactionId,
                        Reason = chargeResult.Message
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Error processing message for {Mobile}", message.Mobile);

                // ارسال به Dead Letter Queue یا صف خطا
                await context.Publish(new BalanceCheckFailedEvent
                {
                    CorrelationId = message.CorrelationId,
                    TransactionId = message.TransactionId,
                    Reason = ex.Message
                });
            }
        }
    }

    // تعریف ایونت‌های مورد نیاز
    public record BalanceCheckCompletedEvent
    {
        public Guid CorrelationId { get; init; }
        public int TransactionId { get; init; }
        public bool IsSuccess { get; init; }
    public string Message { get; set; }
}

    public record BalanceCheckFailedEvent
    {
        public Guid CorrelationId { get; init; }
        public int TransactionId { get; init; }
        public string Reason { get; init; }
    }
