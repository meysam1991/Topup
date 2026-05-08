using Flurl.Http;
using Flurl.Http.Configuration;

 
using Topup.Application.Interfaces;
using Topup.Contract.Common;
using Topup.Shared;

namespace Topup.Infrastructure.ServiceAgents.Hamrah;

public class HamrahServiceAgent(IFlurlClientCache flurlClient, AppSettings appSettings, TransactionStore transactionMockStore) : IHamrahServiceAgent
{
    private static readonly Random _random = new Random();
    public Task<GenericApiResponseDto> CheckIsChargedMobileAsync(string mobile, decimal amount, int transactionId)
    {
        var transaction = transactionMockStore.GetById(transactionId);
        var isSuccess = _random.Next(2) == 0;

        return Task.FromResult(new GenericApiResponseDto
        {
            IsSuccess = isSuccess,
        });
    }
}