using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topup.Application.Interfaces
{
    namespace Topup.Domain.Interfaces
    {
        public interface ISwitchServiceAgent
        {
            Task<SwitchResponse<PurchaseResponse>> SendPurchaseAsync(PurchaseRequest request);
            Task<SwitchResponse<ConfirmationResponse>> SendConfirmationAsync(ConfirmationRequest request);
            Task<SwitchResponse<ReversalResponse>> SendReversalAsync(ReversalRequest request);
        }

        public class PurchaseRequest
        {
            public string Mobile { get; set; }
            public decimal Amount { get; set; }
            public string CorrelationId { get; set; }
            public DateTime Timestamp { get; set; } = DateTime.Now;
        }

        public class PurchaseResponse
        {
            public string SwitchTransactionId { get; set; }
            public string ShaparakTransactionId { get; set; }
            public string Status { get; set; }
            public string Message { get; set; }
        }

        public class ConfirmationRequest
        {
            public string SwitchTransactionId { get; set; }
            public string ReferenceId { get; set; }
        }

        public class ConfirmationResponse
        {
            public string Status { get; set; }
            public string SettlementReference { get; set; }
        }

        public class ReversalRequest
        {
            public string SwitchTransactionId { get; set; }
            public string Reason { get; set; }
        }

        public class ReversalResponse
        {
            public string Status { get; set; }
            public string ReversalReference { get; set; }
        }

        public class SwitchResponse<T>
        {
            public bool IsSuccess { get; set; }
            public T Data { get; set; }
            public string ErrorCode { get; set; }
            public string ErrorMessage { get; set; }

            public static SwitchResponse<T> Success(T data) => new()
            {
                IsSuccess = true,
                Data = data
            };

            public static SwitchResponse<T> Failure(string errorCode, string errorMessage) => new()
            {
                IsSuccess = false,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
        }
    }
}
