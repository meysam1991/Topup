using Newtonsoft.Json;

namespace Topup.Application.Common.Extensions;

public static class SerializeObjectExtension
{
    public static string SerializeObjectIgnoreReferenceLoop<T>(this T value, JsonSerializerSettings? settings = null)
    {
        if (settings != null)
            settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

        return JsonConvert.SerializeObject(value, settings ?? new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
    }
}