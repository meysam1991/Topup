
using Flurl.Http.Configuration;
using Newtonsoft.Json;

namespace Topup.Infrastructure.Common;

internal class FlurlNewtonsoftSerializer(JsonSerializerSettings? settings = null) : ISerializer
{
    public T? Deserialize<T>(string s)
    {
        return JsonConvert.DeserializeObject<T>(s, settings);
    }

    public T? Deserialize<T>(Stream stream)
    {
        using var reader = new StreamReader(stream);
        return Deserialize<T>(reader.ReadToEnd());
    }

    public string Serialize(object obj)
    {
        return JsonConvert.SerializeObject(obj, settings);
    }
}