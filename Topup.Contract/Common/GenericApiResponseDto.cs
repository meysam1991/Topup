namespace Topup.Contract.Common;

public class GenericApiResponseDto
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public int? ErrorCode { get; set; }
}

public sealed class GenericApiResponseDto<TResult> : GenericApiResponseDto
{
    public TResult? Data { get; set; }
}