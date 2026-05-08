
using Topup.Application.Common.Enums;
using Topup.Application.Common.Models;

namespace Topup.Application.Common.Mappings;

public static class MappingExtensions
{
    public static ServiceResponse<T> CastToServiceResponse<T>(this T response) => new(response);

    public static ServiceResponse<T> CastToServiceResponse<T>(this T response, ErrorRepository error) => new(response, error);

    public static DefaultServiceResponse CastToServiceResponse(this ErrorRepository error) => new(error);

    public static DefaultServiceResponse CastToServiceResponse(this ErrorRepository error, string extraInfo) => new(error, extraInfo);
}