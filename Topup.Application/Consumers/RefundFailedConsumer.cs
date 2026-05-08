using MassTransit;
using Microsoft.Extensions.Logging;
 
using Topup.Domain.Interface.Topup.Domain.Interfaces;

namespace Topup.Application.Consumers
{
    public class RefundFailedConsumer : IConsumer<RefundFailedEvent>
    {
        private readonly ILogger<RefundFailedConsumer> _logger;
        private readonly IIdempotencyService _idempotencyService;

        public RefundFailedConsumer(ILogger<RefundFailedConsumer> logger, IIdempotencyService idempotencyService)
        {
            _logger = logger;
            _idempotencyService = idempotencyService;
        }

        public async Task Consume(ConsumeContext<RefundFailedEvent> context)
        {
            var message = context.Message;

            _logger.LogCritical("🚨 CRITICAL: Refund failed for Transaction {TransactionId}. Error: {Error}. Need Manual Intervention!",
                message.TransactionId, message.Error);

            // ذخیره در Dead Letter برای بررسی دستی
            await _idempotencyService.SaveToDeadLetter(
                message.TransactionId,
                "Refund Failed - Manual Intervention Required",
                $"Error: {message.Error}, Reason: {message.Reason}, Timestamp: {DateTime.Now}");

             
        }
    }

    public record RefundFailedEvent
    {
        public int TransactionId { get; init; }
        public string Reason { get; init; }
        public string Error { get; init; }
        public DateTime Timestamp { get; init; }
    }
}
