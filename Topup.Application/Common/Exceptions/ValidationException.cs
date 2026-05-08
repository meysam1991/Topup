using FluentValidation.Results;
using Topup.Application.Common.Enums;
using Topup.Application.Common.Mappings;
using Topup.Application.Common.Models;

namespace Topup.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public ValidationException(IEnumerable<ValidationFailure> failures)
    {
        var error = failures.FirstOrDefault();
        if (error == null)
        {
            ServiceResponse = ErrorRepository.Unknown.CastToServiceResponse();
            return;
        }

        if (!int.TryParse(error.ErrorCode, out var errorCode))
        {
            ServiceResponse = ErrorRepository.Unknown.CastToServiceResponse();
            return;
        }

        ServiceResponse = ((ErrorRepository)errorCode).CastToServiceResponse();
    }

    public DefaultServiceResponse ServiceResponse
    {
        get;
        set;
    }
}