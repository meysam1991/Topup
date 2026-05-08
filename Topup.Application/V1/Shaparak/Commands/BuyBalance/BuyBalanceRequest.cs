using MassTransit;
using MassTransit.Caching.Internals;
using MediatR;
using Microsoft.Extensions.Logging;
using Topup.Agent.Models.BuyBalance;
using Topup.Application.Common.Mappings;
using Topup.Application.Common.Models;
using Topup.Application.Consumers;
using Topup.Application.Interfaces;
using Topup.Application.Interfaces.Topup.Domain.Interfaces;
using Topup.Domain.Entities;
using Topup.Domain.Interface.Topup.Domain.Interfaces;
using Topup.Infrastructure;

namespace Topup.Application.V1.Shaparak.Commands.BuyBalance;

public record BuyBalanceRequest(string Mobile, decimal Amount) : IRequest<ServiceResponse<bool>>;

public class BuyBalanceRequestHandler(
    ISwitchServiceAgent switchServiceAgent,  // ✅ تغییر: استفاده از Switch به جای Shaparak
    IHamrahServiceAgent hamrahServiceAgent,
    TransactionStore transactionStore,
    IIdempotencyService idempotencyService,
    ILogger<BuyBalanceRequestHandler> logger,
    ISendEndpointProvider sendEndpointProvider)
    : IRequestHandler<BuyBalanceRequest, ServiceResponse<bool>>
{
    public async Task<ServiceResponse<bool>> Handle(
        BuyBalanceRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Idempotency Check (جلوگیری از تراکنش تکراری)
        var idempotencyKey = $"{request.Mobile}_{request.Amount}_{DateTime.Now:yyyyMMddHHmm}";
        if (await idempotencyService.IsProcessedAsync(idempotencyKey))
        {
            logger.LogWarning("Duplicate request detected for {Mobile}", request.Mobile);
            return  false.CastToServiceResponse<bool>(Common.Enums.ErrorRepository.Unknown);
        }

        // 2. ایجاد تراکنش جدید
        var transaction = new TransactionMock
        {
            Mobile = request.Mobile,
            Amount = request.Amount,
            State = Domain.Enums.TransactionState.Initiated,
          
            IsFinal = false,
            Message = "شروع فرآیند شارژ"
        };
        transactionStore.Add(transaction);

        try
        {
            // 3. ✅ ارسال تراکنش PURCHASE به سوئیچ (نه مستقیم به شاپرک)
            logger.LogInformation("Sending PURCHASE transaction to Switch for mobile {Mobile}, transaction {Id}",
                request.Mobile, transaction.Id);

            var purchaseResponse = await switchServiceAgent.SendPurchaseAsync(new PurchaseRequest
            {
                Mobile = request.Mobile,
                Amount = request.Amount,
                CorrelationId = idempotencyKey
            });

            if (!purchaseResponse.IsSuccess)
            {
                transaction.State = Domain.Enums.TransactionState.Failed;
                transaction.Message = $"Purchase failed: {purchaseResponse.ErrorMessage}";
                logger.LogError("Purchase failed: {Error}", purchaseResponse.ErrorMessage);
              //  return new ServiceResponse<bool>(false, purchaseResponse.ErrorMessage);
              return false.CastToServiceResponse(Common.Enums.ErrorRepository.Unknown);
            }

            // ذخیره اطلاعات تراکنش از سوئیچ
            transaction.SwitchTransactionId = purchaseResponse.Data.SwitchTransactionId;
            transaction.ShaparakTransactionId = purchaseResponse.Data.ShaparakTransactionId;
            transaction.State = Domain.Enums.TransactionState.Authorized;
            transaction.Message = "تراکنش توسط سوئیچ مجاز شد";
            logger.LogInformation("Purchase authorized. SwitchId: {SwitchId}", transaction.SwitchTransactionId);

            // 4. ارسال پیام به صف برای انجام شارژ با همراه اول
            var sendEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:buy-balance-queue"));

            var message = new BuyBalanceRequestMessage
            {
                CorrelationId = Guid.NewGuid(),
                Mobile = request.Mobile,
                Amount = request.Amount,
                TransactionId = transaction.Id,
                SwitchTransactionId = transaction.SwitchTransactionId  // ✅ ارسال SwitchTransactionId
            };
            await sendEndpoint.Send(message, cancellationToken);

            return true.CastToServiceResponse();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in BuyBalanceRequestHandler");
            transaction.State = Domain.Enums.TransactionState.Failed;
            transaction.Message = ex.Message;
            //return new ServiceResponse<bool>(false, "خطای سیستمی");
            return false.CastToServiceResponse(Common.Enums.ErrorRepository.Unknown);
        }
    }
}

// ✅ به روز رسانی مدل پیام
