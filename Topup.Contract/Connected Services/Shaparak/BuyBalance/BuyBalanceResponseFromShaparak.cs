namespace Topup.Agent.Models.BuyBalance;
 
    public class BuyBalanceResponseDto
{
    public Guid CorrelationId { get; init; }
    public string Mobile { get; init; } = null!;
    public decimal Amount { get; init; }
    public int TransactionId { get; init; }  
}
 
