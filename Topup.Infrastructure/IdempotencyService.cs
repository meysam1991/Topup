using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topup.Domain.Interface.Topup.Domain.Interfaces;

namespace Topup.Infrastructure
{
    namespace Topup.Infrastructure.Services
    {
        public class InMemoryIdempotencyService : IIdempotencyService
        {
            private readonly ConcurrentDictionary<string, (int TransactionId, DateTime ProcessedAt)> _processedKeys = new();
            private readonly List<DeadLetterEntry> _deadLetters = new();
            private readonly ILogger<InMemoryIdempotencyService> _logger;
            private readonly object _deadLetterLock = new();

            public InMemoryIdempotencyService(ILogger<InMemoryIdempotencyService> logger)
            {
                _logger = logger;
            }

            public Task<bool> IsProcessedAsync(string idempotencyKey)
            {
                var isProcessed = _processedKeys.ContainsKey(idempotencyKey);
                if (isProcessed)
                {
                    _logger.LogWarning("Duplicate request detected for key: {IdempotencyKey}", idempotencyKey);
                }
                return Task.FromResult(isProcessed);
            }

            public Task MarkAsProcessedAsync(string idempotencyKey, int transactionId)
            {
                _processedKeys.TryAdd(idempotencyKey, (transactionId, DateTime.Now));
                _logger.LogInformation("Marked {IdempotencyKey} as processed for transaction {TransactionId}",
                    idempotencyKey, transactionId);

                // Cleanup old entries (older than 24 hours)
                CleanupOldEntries();

                return Task.CompletedTask;
            }

            public Task SaveToDeadLetter(int transactionId, string reason, string details)
            {
                lock (_deadLetterLock)
                {
                    _deadLetters.Add(new DeadLetterEntry
                    {
                        TransactionId = transactionId,
                        Reason = reason,
                        Details = details,
                        Timestamp = DateTime.Now
                    });
                }

                _logger.LogError("Transaction {TransactionId} moved to Dead Letter Queue - Reason: {Reason}, Details: {Details}",
                    transactionId, reason, details);

                return Task.CompletedTask;
            }

            private void CleanupOldEntries()
            {
                var cutoff = DateTime.Now.AddHours(-24);
                foreach (var key in _processedKeys.Keys.ToList())
                {
                    if (_processedKeys.TryGetValue(key, out var value) && value.ProcessedAt < cutoff)
                    {
                        _processedKeys.TryRemove(key, out _);
                    }
                }
            }

            private class DeadLetterEntry
            {
                public int TransactionId { get; set; }
                public string Reason { get; set; }
                public string Details { get; set; }
                public DateTime Timestamp { get; set; }
            }
        }
    }
}
