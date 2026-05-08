using Microsoft.Extensions.Logging;
using Topup.Application.Interfaces;
using Topup.Application.Interfaces.Topup.Domain.Interfaces;
using Topup.Domain.Entities;
using Topup.Domain.Interface.Topup.Domain.Interfaces;
using Topup.Infrastructure;
///از این راه هم میتوان استفاده کرد و نیازی به صف نداره
namespace Topup.Application
{
    namespace Topup.Application.Orchestrator
    {
        public class TopupOrchestrator : ITopupOrchestrator
        {
            private readonly ISwitchServiceAgent _switchAgent;
            private readonly IHamrahServiceAgent _hamrahAgent;
            private readonly TransactionStore _transactionStore;
            private readonly IIdempotencyService _idempotencyService;
            private readonly ILogger<TopupOrchestrator> _logger;

            public TopupOrchestrator(
                ISwitchServiceAgent switchAgent,
                IHamrahServiceAgent hamrahAgent,
                TransactionStore transactionStore,
                IIdempotencyService idempotencyService,
                ILogger<TopupOrchestrator> logger)
            {
                _switchAgent = switchAgent;
                _hamrahAgent = hamrahAgent;
                _transactionStore = transactionStore;
                _idempotencyService = idempotencyService;
                _logger = logger;
            }

            public async Task<TopupResult> ExecuteAsync(TopupRequest request)
            {
                _logger.LogInformation("Starting Topup orchestration for mobile {Mobile}, amount {Amount}, key {Key}",
                    request.Mobile, request.Amount, request.IdempotencyKey);

                // 1. بررسی Idempotency
                if (await _idempotencyService.IsProcessedAsync(request.IdempotencyKey))
                {
                    _logger.LogWarning("Duplicate request detected: {IdempotencyKey}", request.IdempotencyKey);
                    return TopupResult.Duplicate("درخواست تکراری است");
                }

                // 2. ایجاد تراکنش جدید
                var transaction = new  TransactionMock
                {
                    Mobile = request.Mobile,
                    Amount = request.Amount,
                    State = Domain.Enums.TransactionState.Initiated,
                    Message = "شروع فرآیند شارژ"
                };
                _transactionStore.Add(transaction);

                try
                {
                    // 3. ارسال تراکنش خرید به سوئیچ
                    _logger.LogInformation("Step 1: Sending PURCHASE to Switch for transaction {TransactionId}", transaction.Id);

                    var purchaseResult = await _switchAgent.SendPurchaseAsync(new PurchaseRequest
                    {
                        Mobile = request.Mobile,
                        Amount = request.Amount,
                        CorrelationId = request.IdempotencyKey
                    });

                    if (!purchaseResult.IsSuccess)
                    {
                        await HandlePurchaseFailure(transaction, purchaseResult.ErrorMessage);
                        return TopupResult.Failure($"خطا در خرید: {purchaseResult.ErrorMessage}");
                    }

                    transaction.SetAuthorized(
                        purchaseResult.Data.SwitchTransactionId,
                        purchaseResult.Data.ShaparakTransactionId
                    );
                    _transactionStore.Update(transaction);
                    _logger.LogInformation("Purchase authorized. SwitchId: {SwitchId}", transaction.SwitchTransactionId);

                    // 4. انجام شارژ با همراه اول (با Retry)
                    _logger.LogInformation("Step 2: Executing Topup with Hamrah for transaction {TransactionId}", transaction.Id);

                    var topupResult = await ExecuteTopupWithRetry(transaction);

                    if (topupResult.IsSuccess)
                    {
                        // 5. ارسال تراکنش تأییدیه به سوئیچ
                        _logger.LogInformation("Step 3: Sending CONFIRMATION to Switch for transaction {TransactionId}", transaction.Id);

                        var confirmResult = await _switchAgent.SendConfirmationAsync(new ConfirmationRequest
                        {
                            SwitchTransactionId = transaction.SwitchTransactionId,
                            ReferenceId = topupResult.ReferenceId
                        });

                        if (confirmResult.IsSuccess)
                        {
                            transaction.SetCompleted(topupResult.ReferenceId);
                            _transactionStore.Update(transaction);
                            await _idempotencyService.MarkAsProcessedAsync(request.IdempotencyKey, transaction.Id);

                            _logger.LogInformation("Topup completed successfully for transaction {TransactionId}", transaction.Id);
                            return TopupResult.Success(transaction.Id, "شارژ با موفقیت انجام شد");
                        }

                        // تأییدیه ناموفق - نیاز به اصلاحیه
                        _logger.LogWarning("Confirmation failed for transaction {TransactionId}, initiating reversal", transaction.Id);
                        await SendReversalWithRetry(transaction, $"Confirmation failed: {confirmResult.ErrorMessage}");
                        return TopupResult.Failure("خطا در تأیید نهایی - وجه برگشت داده شد");
                    }

                    // شارژ ناموفق - نیاز به اصلاحیه
                    _logger.LogWarning("Topup failed for transaction {TransactionId}, initiating reversal", transaction.Id);
                    await SendReversalWithRetry(transaction, topupResult.ErrorMessage);
                    return TopupResult.Failure(topupResult.ErrorMessage);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in orchestration for transaction {TransactionId}", transaction.Id);
                    await HandleCriticalError(transaction, ex);
                    return TopupResult.Failure("خطای سیستمی - لطفاً بعداً تلاش کنید");
                }
            }

            private async Task<HamrahTopupResult> ExecuteTopupWithRetry(TransactionMock transaction)
            {
                int maxRetries = 3;
                int baseDelaySeconds = 2;

                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    _logger.LogInformation("Topup attempt {Attempt}/{MaxRetries} for transaction {TransactionId}",
                        attempt, maxRetries, transaction.Id);

                    var result = await _hamrahAgent.CheckIsChargedMobileAsync(
                        transaction.Mobile,
                        transaction.Amount,
                        transaction.Id);

                    if (result.IsSuccess)
                    {
                        return HamrahTopupResult.Success($"HAM-{DateTime.Now:yyyyMMddHHmmss}-{transaction.Id}");
                    }

                    if (attempt == maxRetries)
                    {
                        transaction.SetFailed($"Topup failed after {maxRetries} attempts: {result.Message}", true);
                        _transactionStore.Update(transaction);
                        return HamrahTopupResult.Failure(result.Message);
                    }

                    transaction.IncrementRetry();
                    _transactionStore.Update(transaction);

                    var delaySeconds = baseDelaySeconds * (int)Math.Pow(2, attempt - 1);
                    _logger.LogInformation("Retry {Attempt} failed. Waiting {Delay} seconds before next retry",
                        attempt, delaySeconds);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                }

                return HamrahTopupResult.Failure("Max retries exceeded");
            }

            private async Task SendReversalWithRetry(TransactionMock transaction, string reason, int maxRetries = 3)
            {
                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    _logger.LogInformation("Reversal attempt {Attempt}/{MaxRetries} for transaction {TransactionId}",
                        attempt, maxRetries, transaction.Id);

                    var reversalResult = await _switchAgent.SendReversalAsync(new ReversalRequest
                    {
                        SwitchTransactionId = transaction.SwitchTransactionId,
                        Reason = reason
                    });

                    if (reversalResult.IsSuccess)
                    {
                        transaction.SetReversed();
                        _transactionStore.Update(transaction);
                        _logger.LogInformation("Reversal successful for transaction {TransactionId}", transaction.Id);
                        return;
                    }

                    if (attempt == maxRetries)
                    {
                        transaction.State = Domain.Enums.TransactionState.DeadLetter;
                        transaction.LastError = $"Reversal failed after {maxRetries} attempts: {reversalResult.ErrorMessage}";
                        _transactionStore.Update(transaction);

                        await _idempotencyService.SaveToDeadLetter(
                            transaction.Id,
                            "Reversal failed",
                            $"SwitchId: {transaction.SwitchTransactionId}, Reason: {reason}, Error: {reversalResult.ErrorMessage}");

                        _logger.LogError("Reversal failed permanently for transaction {TransactionId}", transaction.Id);
                        return;
                    }

                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                }
            }

            private async Task HandlePurchaseFailure(TransactionMock transaction, string error)
            {
                transaction.SetFailed($"Purchase failed: {error}", false);
                _transactionStore.Update(transaction);
                _logger.LogWarning("Purchase failed for transaction {TransactionId}: {Error}", transaction.Id, error);
            }

            private async Task HandleCriticalError(TransactionMock transaction, Exception ex)
            {
                transaction.State = Domain.Enums.TransactionState.DeadLetter;
                transaction.LastError = ex.Message;
                _transactionStore.Update(transaction);

                await _idempotencyService.SaveToDeadLetter(
                    transaction.Id,
                    "Critical system error",
                    ex.ToString());
            }
        }

        public class HamrahTopupResult
        {
            public bool IsSuccess { get; set; }
            public string ReferenceId { get; set; }
            public string ErrorMessage { get; set; }

            public static HamrahTopupResult Success(string referenceId) => new()
            {
                IsSuccess = true,
                ReferenceId = referenceId
            };

            public static HamrahTopupResult Failure(string errorMessage) => new()
            {
                IsSuccess = false,
                ErrorMessage = errorMessage
            };
        }
    }
}
