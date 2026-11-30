using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class JsonExtensions
    {
        public static TPoco AsPoco<TPoco>(this HttpContent httpContent)
            => httpContent
                .ReadAsStringAsync()
                .GetAwaiter()
                .GetResult()
                .AsPoco<TPoco>();

        public static TPoco AsPoco<TPoco>(this string json)
            => string.IsNullOrWhiteSpace(json)
                ? default
                : JsonConvert.DeserializeObject<TPoco>(json,
                    new JsonSerializerSettings
                    {
                        MaxDepth = 10,
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    });
    }
}