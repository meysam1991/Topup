using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topup.Domain.Interface
{
    namespace Topup.Domain.Interfaces
    {
        public interface ITopupOrchestrator
        {
            Task<TopupResult> ExecuteAsync(TopupRequest request);
        }

        public class TopupRequest
        {
            public string IdempotencyKey { get; set; }
            public string Mobile { get; set; }
            public decimal Amount { get; set; }
        }

        public class TopupResult
        {
            public bool IsSuccess { get; set; }
            public bool IsDuplicate { get; set; }
            public int TransactionId { get; set; }
            public string Status { get; set; }
            public string Message { get; set; }

            public static TopupResult Success(int transactionId, string message) => new()
            {
                IsSuccess = true,
                TransactionId = transactionId,
                Status = "COMPLETED",
                Message = message
            };

            public static TopupResult Failure(string message) => new()
            {
                IsSuccess = false,
                Status = "FAILED",
                Message = message
            };

            public static TopupResult Duplicate(string message) => new()
            {
                IsSuccess = false,
                IsDuplicate = true,
                Status = "DUPLICATE",
                Message = message
            };
        }
    }
}
