using Flurl.Http.Configuration;

using Topup.Agent.Models.BuyBalance;
 
using Topup.Application.Interfaces;
using Topup.Contract.Common;
using Topup.Domain.Entities;
 
using Topup.Shared;



namespace Topup.Infrastructure.ServiceAgents.Shaparak;

public class ShaparakServiceAgent(IFlurlClientCache flurlClient, AppSettings appSettings, TransactionStore transactionStore) : IShaparakServiceAgent
{


   
    private int _counter;
 
    public async Task<GenericApiResponseDto<BuyBalanceResponseDto>> BuyBalanceAsync(string mobile, decimal amount, CancellationToken cancellationToken)
    {

        //to do async request with flurl to shaparak
        await Task.Delay(100, cancellationToken);

        _counter = transactionStore.LastId();
        var isSuccess = _counter % 2 != 0; // فرد: موفق، زوج: خطا
        var newTransaction = new TransactionMock
        {
            Amount = amount,
            Id = ++_counter,
            Mobile = mobile,
         
            Message= isSuccess ? "خرید با موفقیت انجام شد" : "خطا در ارتباط با شاپرک"
        };
       // lock (_lock)
        //{
            transactionStore.Add(newTransaction);
      //  }
        return new GenericApiResponseDto<BuyBalanceResponseDto>
        {
            Data = isSuccess ? new BuyBalanceResponseDto
            {
                Amount = amount,
                CorrelationId = Guid.NewGuid(),
                Mobile = mobile,
                TransactionId = newTransaction.Id
            } : null,
            IsSuccess = isSuccess,
            Message = isSuccess ? "خرید با موفقیت انجام شد" : "خطا در ارتباط با شاپرک"
        };

    }

    public Task<GenericApiResponseDto<bool>> CheckBalanceAsync(string mobile, decimal amount)
    {
        throw new NotImplementedException();
    }

    public void ConfirmCharegedAsync(int transactionId)
    {
        var transaction = transactionStore.GetById(transactionId);
        transaction.IsFinal = true;
        

    }

    public async Task<GenericApiResponseDto<bool>> RefundTransactionAsync(int transactionId, string reason, CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken);
        return new GenericApiResponseDto<bool>
        {
            IsSuccess=true
        };
    }
}