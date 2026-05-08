using Topup.Api.Infra.ExceptionHandling;

namespace BrokerPanel.Online.Api.Infrastructure.ExceptionHandling.Extensions;

public static class AppBuilderExtensions
{
    public static IApplicationBuilder UseApiExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<Middleware>();
}