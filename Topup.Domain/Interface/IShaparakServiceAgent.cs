


using Topup.Agent.Models.BuyBalance;
using Topup.Contract.Common;

namespace Topup.Application.Interfaces;

public interface IShaparakServiceAgent
{
    Task<GenericApiResponseDto<BuyBalanceResponseDto>> BuyBalanceAsync(string mobile,decimal amount, CancellationToken cancellationToken);
    Task<GenericApiResponseDto<bool>> CheckBalanceAsync(string mobile, decimal amount);
    void ConfirmCharegedAsync(int transactionId);
    Task<GenericApiResponseDto<bool>> RefundTransactionAsync(int transactionId, string reason, CancellationToken cancellationToken);
}