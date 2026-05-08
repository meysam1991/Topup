
 
using Topup.Contract.Common;



namespace Topup.Application.Interfaces;

public interface IHamrahServiceAgent
{
    Task<GenericApiResponseDto> CheckIsChargedMobileAsync(string mobile, decimal amount,int transactionId);
}