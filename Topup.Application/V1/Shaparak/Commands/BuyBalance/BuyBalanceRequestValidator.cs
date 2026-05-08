using FluentValidation;
using Topup.Application.Common.Enums;

namespace Topup.Application.V1.Shaparak.Commands.BuyBalance;

public class BuyBalanceRequestValidator : AbstractValidator<BuyBalanceRequest>
{
    public BuyBalanceRequestValidator()
    {
         
     RuleFor(r => r.Mobile)
    .NotEmpty().WithMessage(ErrorRepository.InvalidRequestValue.GetHashCode().ToString())
    .Matches(@"^09\d{9}$")
    .WithMessage(ErrorRepository.InvalidMobile.GetHashCode().ToString())
    .WithErrorCode(ErrorRepository.InvalidMobile.GetHashCode().ToString());
    }
}