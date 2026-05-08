using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topup.Application.Interfaces.Topup.Domain.Interfaces;

namespace Topup.Infrastructure.ServiceAgents
{
    namespace Topup.Infrastructure.Services
    {
        public class SwitchMockServiceAgent : ISwitchServiceAgent
        {
            private readonly ILogger<SwitchMockServiceAgent> _logger;
            private static int _purchaseCounter = 0;
            private static int _confirmCounter = 0;
            private static int _reversalCounter = 0;
            private readonly Random _random = new Random();

            public SwitchMockServiceAgent(ILogger<SwitchMockServiceAgent> logger)
            {
                _logger = logger;
            }

            public Task<SwitchResponse<PurchaseResponse>> SendPurchaseAsync(PurchaseRequest request)
            {
                _purchaseCounter++;
                _logger.LogInformation("Switch: Received PURCHASE request for mobile {Mobile}, amount {Amount}",
                    request.Mobile, request.Amount);

                // شبیه‌سازی延迟 شبکه
                Task.Delay(_random.Next(50, 200)).Wait();

                var randomValue = _random.Next(1, 11);

                // 70% موفق، 30% خطا
                if (randomValue <= 7)
                {
                    var response = new PurchaseResponse
                    {
                        SwitchTransactionId = $"SW{DateTime.Now:yyyyMMddHHmmss}{_purchaseCounter}",
                        ShaparakTransactionId = $"SP{Guid.NewGuid():N}",
                        Status = "AUTHORIZED",
                        Message = "تراکنش خرید با موفقیت در سوئیچ ثبت شد"
                    };

                    _logger.LogInformation("Switch: PURCHASE authorized - SwitchId: {SwitchId}",
                        response.SwitchTransactionId);

                    return Task.FromResult(SwitchResponse<PurchaseResponse>.Success(response));
                }

                if (randomValue <= 9)
                {
                    _logger.LogWarning("Switch: PURCHASE business error");
                    return Task.FromResult(SwitchResponse<PurchaseResponse>.Failure(
                        "BUSINESS_ERROR", "سقف مجاز شارژ روزانه رد شده است"));
                }

                _logger.LogError("Switch: PURCHASE technical error");
                return Task.FromResult(SwitchResponse<PurchaseResponse>.Failure(
                    "TECHNICAL_ERROR", "خطا در ارتباط با سوئیچ"));
            }

            public Task<SwitchResponse<ConfirmationResponse>> SendConfirmationAsync(ConfirmationRequest request)
            {
                _confirmCounter++;
                _logger.LogInformation("Switch: Received CONFIRMATION request for SwitchId: {SwitchId}",
                    request.SwitchTransactionId);

                Task.Delay(_random.Next(30, 100)).Wait();

                var randomValue = _random.Next(1, 11);

                // 85% موفق
                if (randomValue <= 8)
                {
                    var response = new ConfirmationResponse
                    {
                        Status = "CONFIRMED",
                        SettlementReference = $"STL{Guid.NewGuid():N}"
                    };

                    _logger.LogInformation("Switch: CONFIRMATION successful - SettlementRef: {SettlementRef}",
                        response.SettlementReference);

                    return Task.FromResult(SwitchResponse<ConfirmationResponse>.Success(response));
                }

                _logger.LogWarning("Switch: CONFIRMATION failed");
                return Task.FromResult(SwitchResponse<ConfirmationResponse>.Failure(
                    "CONFIRMATION_FAILED", "تأییدیه توسط سوئیچ رد شد - لطفاً مجدد تلاش کنید"));
            }

            public Task<SwitchResponse<ReversalResponse>> SendReversalAsync(ReversalRequest request)
            {
                _reversalCounter++;
                _logger.LogInformation("Switch: Received REVERSAL request for SwitchId: {SwitchId}, Reason: {Reason}",
                    request.SwitchTransactionId, request.Reason);

                Task.Delay(_random.Next(40, 150)).Wait();

                var randomValue = _random.Next(1, 11);

                // 90% موفق
                if (randomValue <= 9)
                {
                    var response = new ReversalResponse
                    {
                        Status = "REVERSED",
                        ReversalReference = $"REV{Guid.NewGuid():N}"
                    };

                    _logger.LogInformation("Switch: REVERSAL successful - ReversalRef: {ReversalRef}",
                        response.ReversalReference);

                    return Task.FromResult(SwitchResponse<ReversalResponse>.Success(response));
                }

                _logger.LogError("Switch: REVERSAL failed");
                return Task.FromResult(SwitchResponse<ReversalResponse>.Failure(
                    "REVERSAL_FAILED", "امکان انجام اصلاحیه وجود ندارد - نیاز به بررسی دستی"));
            }
        }
    }
}
