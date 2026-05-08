
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using Topup.Application.Common.Extensions;
using Topup.Application.Common.Models;

namespace Topup.Api.Infra.Extensions;

public static class HttpResponseExtension
{
    public static async Task WriteDefaultServiceResponseAsync(this HttpResponse response, DefaultServiceResponse defaultServiceResponse)
    {
        var jsonSerializerSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        response.StatusCode = (int)HttpStatusCode.OK;
        var result = defaultServiceResponse.SerializeObjectIgnoreReferenceLoop(jsonSerializerSettings);
        response.ContentType = "application/json";
        await response.WriteAsync(result);
    }
}