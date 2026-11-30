using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace CalculateFunding.EndToEnd.TestSupport.Config
{
    public static class SettingsService
    {
        public static IConfiguration Configuration { get; set; }

        public static IDictionary<string, ApiOptions> ApiOptions = new Dictionary<string, ApiOptions>();

        public static AzureOptions AzureOptions = new AzureOptions { SignalR = new SignalROptions() };

        public static AzureBearerTokenOptions AzureBearerTokenOptions = new AzureBearerTokenOptions();

        public static void InitializeConfig()
        {
            Configuration = new ConfigurationBuilder()
#if DEBUG
                .AddJsonFile("appsettings.Development.json")
#else
                .AddJsonFile("appsettings.json")
#endif
                .AddEnvironmentVariables()
                .Build();

            BindApiOptions(
                Constants.ApiClients.SpecsClient,
                Constants.ApiClients.CalcsClient,
                Constants.ApiClients.DatasetsClient,
                Constants.ApiClients.ResultsClient,
                Constants.ApiClients.ProvidersClient,
                Constants.ApiClients.PublishingClient,
                Constants.ApiClients.PoliciesClient,
                Constants.ApiClients.ScenariosClient,
                Constants.ApiClients.TestEngineClient,
                Constants.ApiClients.UsersClient,
                Constants.ApiClients.JobsClient,
                Constants.ApiClients.ProfilingClient);

            BindAzureBearerTokenOptions();

            BindSignalR();
        }

        private static void BindApiOptions(params string[] apiClients)
        {
            foreach (string apiClient in apiClients)
            {
                ApiOptions apiOptions = new ApiOptions();

                Configuration.Bind(apiClient, apiOptions);

                ApiOptions.Add(apiClient, apiOptions);
            }
        }

        private static void BindAzureBearerTokenOptions()
        {
            Configuration.Bind("providerProfilingAzureBearerTokenOptions", AzureBearerTokenOptions);
        }

        private static void BindSignalR()
        {
            Configuration.Bind("Azure", AzureOptions);
        }
    }
}
