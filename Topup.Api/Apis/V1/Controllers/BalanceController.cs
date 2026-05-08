
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Topup.Api.Apis.Common.Controllers;
using Topup.Api.Apis.V1.Models;
using Topup.Application.Common.Mappings;
using Topup.Application.Common.Models;
using Topup.Application.V1.Shaparak.Commands.BuyBalance;
using Topup.Domain.Entities;
using Topup.Infrastructure;


namespace Topup.Api.Apis.V1.Controllers;

 
public class BalanceController(ISender sender, TransactionStore transaction) : BaseController
{
    // <summary>
    // خرید شارژ
    // </summary>
    // <param name = "cancellationToken" ></ param >
    // <param name = "mobile" ></ param >
    // <param name = "amount" ></ param >
    // < returns ></ returns >
    [HttpPost("")]
    [ProducesResponseType(typeof(ServiceResponse<bool>), 200)]
    public async Task<ServiceResponse<bool>> BuyBalanceAsync([FromBody] BuyBalanceRequestViewModel model, CancellationToken cancellationToken)
    {
        return await sender.Send(new BuyBalanceRequest(model.Mobile,model.Amount), cancellationToken);
    }
    [HttpGet("")]
    [ProducesResponseType(typeof(ServiceResponse<bool>), 200)]
    public async Task<ServiceResponse<List<TransactionMock>>> GetAllTransactionAsync( CancellationToken cancellationToken)
    {
        return  transaction.GetAll().CastToServiceResponse();
    }

}