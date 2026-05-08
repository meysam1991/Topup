using Newtonsoft.Json;
using Topup.Application.Common.Enums;
using Topup.Application.Common.Extensions;

namespace Topup.Application.Common.Models;

public interface IServiceResponse
{
    public bool IsSuccess { get; }

    public string Message { get; }

    public ErrorRepository ErrorCode { get; }

    public ServiceResponseProblemDetail? ProblemDetail { get; }
}

public class DefaultServiceResponse : ServiceResponse<int?>
{
    public DefaultServiceResponse(ErrorRepository errorCode, string? extraInfo = null) : base(errorCode, extraInfo)
    {
    }

    public DefaultServiceResponse(ErrorRepository errorCode, ServiceResponseProblemDetail serviceResponseProblemDetail, string? extraInfo = null) : base(errorCode, serviceResponseProblemDetail, extraInfo)
    {
    }
}

public class ServiceResponse<T> : IServiceResponse
{
    public ServiceResponse(ErrorRepository errorCode, string? extraInfo = null)
    {
        IsSuccess = errorCode == ErrorRepository.None;
        Message = $"{(string.IsNullOrEmpty(extraInfo) ? errorCode.DisplayName() : $"{errorCode.DisplayName()} - {extraInfo}")}";
        ErrorCode = errorCode;
    }

    public ServiceResponse(ErrorRepository errorCode, ServiceResponseProblemDetail serviceResponseProblemDetail, string? extraInfo = null)
    {
        IsSuccess = errorCode == ErrorRepository.None;
        Message = $"{(string.IsNullOrEmpty(extraInfo) ? errorCode.DisplayName() : $"{errorCode.DisplayName()} - {extraInfo}")}";
        ErrorCode = errorCode;
        ProblemDetail = serviceResponseProblemDetail.ExposeInResponse ? serviceResponseProblemDetail : null;
    }

    public ServiceResponse(T data)
    {
        IsSuccess = true;
        Message = ErrorRepository.None.DisplayName();
        ErrorCode = ErrorRepository.None;
        Data = data;
    }

    public ServiceResponse(T data, ErrorRepository errorCode)
    {
        IsSuccess = errorCode == ErrorRepository.None;
        Message = errorCode.DisplayName();
        ErrorCode = errorCode;
        Data = data;
    }

    public bool IsSuccess { get; }

    public string Message { get; }

    public ErrorRepository ErrorCode { get; }

    public T? Data { get; }

    public ServiceResponseProblemDetail? ProblemDetail { get; }
}

public class ServiceResponseProblemDetail(bool exposeInResponse)
{
    public string Exception { get; set; } = null!;

    [System.Text.Json.Serialization.JsonIgnore]
    [JsonIgnore]
    public bool ExposeInResponse { get; } = exposeInResponse;
}