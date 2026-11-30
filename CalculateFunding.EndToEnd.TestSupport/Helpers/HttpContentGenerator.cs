using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace CalculateFunding.EndToEnd.TestSupport.Helpers
{
    public static class HttpContentGenerator
    {
        public static HttpContent AsJsonStringContent(this object request)
            => CreateStringContent(request);

        public static HttpContent AsJsonStringContent(this string request)
            => CreateRawJsonContent(request);
        
        public static HttpContent CreateStringContent(object requestModel) 
            => new StringContent(JsonConvert.SerializeObject(requestModel), Encoding.UTF8, "application/json");

        public static HttpContent CreateRawJsonContent(string requestModel) 
            => new StringContent(requestModel, Encoding.UTF8, "application/json");
    }
}