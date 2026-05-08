using Flurl.Http;
using Topup.Api.Infra.Extensions;
using Topup.Application.Common.Enums;
using Topup.Application.Common.Exceptions;
 
using Topup.Application.Common.Models;
 
using Topup.Shared;

namespace Topup.Api.Infra.ExceptionHandling;

public class Middleware(RequestDelegate next, AppSettings appSettings)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await HandleExceptionAsync(context, ex, ex.ServiceResponse.ErrorCode);
        }
        catch (CustomeExceptionByErrorCode ex)
        {
            await HandleExceptionAsync(context, ex, ex.ErrorCode);
        }
        catch (FlurlHttpException ex) when (ex.InnerException is TaskCanceledException)
        {
        }
        catch (FlurlHttpException ex)
        {
            var httpCallResponse = await TryGetCallResponseAsync(ex);
            await HandleExceptionAsync(context, ex, ErrorRepository.Unknown, httpCallResponse);
        }
        catch (TaskCanceledException)
        {
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, ErrorRepository.Unknown);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex, ErrorRepository errorCode, string extraInfo = "")
    {
        //LogError(ex, extraInfo);



        var defaultServiceResponse = new DefaultServiceResponse(errorCode);

        await context.Response.WriteDefaultServiceResponseAsync(defaultServiceResponse);

    }


    private async Task<string> TryGetCallResponseAsync(FlurlHttpException ex)
    {
        try
        {
            return
                System.Text.RegularExpressions.Regex.Unescape(await ex.GetResponseStringAsync() ?? "");
        }
        catch
        {
            return "";
        }
    }
}