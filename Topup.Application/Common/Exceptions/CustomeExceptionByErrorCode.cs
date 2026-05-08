using Topup.Application.Common.Enums;

namespace Topup.Application.Common.Exceptions;

public class CustomeExceptionByErrorCode(ErrorRepository errorCode) : Exception
{
    public ErrorRepository ErrorCode { get; set; } = errorCode;
}