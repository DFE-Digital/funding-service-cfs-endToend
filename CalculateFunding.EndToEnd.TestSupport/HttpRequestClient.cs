using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport.Config;
using Newtonsoft.Json.Linq;

namespace CalculateFunding.EndToEnd.TestSupport
{
    public class HttpRequestClient : IDisposable
    {
        private const string AuthKey = "Ocp-Apim-Subscription-Key";
        
        private readonly HttpClient _httpClient;

        public HttpRequestClient(string apiOptionsKey)
        {
            _httpClient = new HttpClient(new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            }, true);
            
            if (!SettingsService.ApiOptions.ContainsKey(apiOptionsKey))
            {
                throw new Exception($"Unable to lookup API configuration based on key '{apiOptionsKey}' from SettingService");
            }

            ApiOptions apiOptions = SettingsService.ApiOptions[apiOptionsKey];

            if (apiOptions == null)
            {
                throw new Exception($"ApiOptions for service '{apiOptionsKey}' returned as null");
            }

            if (string.IsNullOrWhiteSpace(apiOptions.ApiKey))
            {
                throw new Exception($"API key for service '{apiOptionsKey}' is not set");
            }

            if (string.IsNullOrWhiteSpace(apiOptions.ApiEndpoint))
            {
                throw new Exception($"API base URL for service '{apiOptionsKey}' is not set");
            }

            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(AuthKey, apiOptions.ApiKey);
            _httpClient.BaseAddress = new Uri(apiOptions.ApiEndpoint);
            _httpClient.Timeout = TimeSpan.FromMinutes(10);

            if (apiOptionsKey == Constants.ApiClients.ProfilingClient)
            {
                AzureBearerToken azureBearerToken = GetToken().GetAwaiter().GetResult();
                if (azureBearerToken == null)
                {
                    throw new Exception($"Azure Bearer Token returned null for client {apiOptionsKey}");
                }

                if (string.IsNullOrWhiteSpace(azureBearerToken.AccessToken))
                {
                    throw new Exception($"Azure Bearer Access Token returned null for client {apiOptionsKey}");
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", azureBearerToken.AccessToken);
            }
        }

        public async Task<HttpResponseMessage> GetHeadAsync(string requestUri) => await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, requestUri));

        public async Task<HttpResponseMessage> GetAsync(string requestUri) => await _httpClient.GetAsync(requestUri);

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content) => await _httpClient.PostAsync(requestUri, content);

        public async Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content) => await _httpClient.PutAsync(requestUri, content);

        public void Dispose()
        {
            Dispose(true);
        }

        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                _httpClient.Dispose();
            }
        }

        private async Task<AzureBearerToken> GetToken()
        {
            AzureBearerTokenOptions azureBearerTokenOptions = SettingsService.AzureBearerTokenOptions;

            using HttpClient client = new HttpClient();
            
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            IDictionary<string, string> formValues = new Dictionary<string, string>();
            formValues.Add("client_id", azureBearerTokenOptions.ClientId);
            formValues.Add("grant_type", azureBearerTokenOptions.GrantType);
            formValues.Add("scope", azureBearerTokenOptions.Scope);
            formValues.Add("client_secret", azureBearerTokenOptions.ClientSecret);

            using HttpResponseMessage response = await client.PostAsync(azureBearerTokenOptions.Url, new FormUrlEncodedContent(formValues));
            
            if (response.IsSuccessStatusCode)
            {
                JObject jsonResult = JObject.Parse(await response.Content.ReadAsStringAsync());
                string accessToken = (string) jsonResult["access_token"];
                int expiryLength = (int) jsonResult["expires_in"];

                return new AzureBearerToken
                {
                    AccessToken = accessToken,
                    ExpiryLength = expiryLength
                };
            }

            throw new Exception($"Unable to get bearer token from Azure AD. Request status code = '{response?.StatusCode}'");
        }
    }
}