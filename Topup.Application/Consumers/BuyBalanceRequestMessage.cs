 
namespace Topup.Application.Consumers;
 
    public record BuyBalanceRequestMessage
    {
        public Guid CorrelationId { get; init; }
        public string Mobile { get; init; }
        public decimal Amount { get; init; }
        public int TransactionId { get; init; }
        public string SwitchTransactionId { get; init; }  
    }
 