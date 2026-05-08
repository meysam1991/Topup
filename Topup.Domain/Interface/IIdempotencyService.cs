using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topup.Domain.Interface
{
    namespace Topup.Domain.Interfaces
    {
        public interface IIdempotencyService
        {
            Task<bool> IsProcessedAsync(string idempotencyKey);
            Task MarkAsProcessedAsync(string idempotencyKey, int transactionId);
            Task SaveToDeadLetter(int transactionId, string reason, string details);
        }
    }
}
