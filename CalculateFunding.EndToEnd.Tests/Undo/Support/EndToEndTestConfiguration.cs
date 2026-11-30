using CalculateFunding.EndToEnd.Tests.Support;
using Microsoft.Extensions.Configuration;

namespace CalculateFunding.EndToEnd.Tests.Undo.Support
{
    public sealed class EndToEndTestConfiguration
    {
        public EndToEndTestConfiguration(IConfiguration configuration)
        {
            IConfigurationSection cosmosConfiguration = configuration.GetSection("CosmosDbSettings");

            EndToEndTestSettingsSettings = new EndToEndTestSettings(cosmosConfiguration["AuthKey"],
                cosmosConfiguration["Uri"],
                cosmosConfiguration["DatabaseName"]);
            
            IConfigurationSection blobConfiguration = configuration.GetSection("AzureStorageSettings");

            BlobStorageConnectionString = blobConfiguration["ConnectionString"];    
            JobsConfiguration = GetApiConfiguration(configuration, "jobsClient");
            PublishingConfiguration = GetApiConfiguration(configuration, "publishingClient");
        }

        private ApiConfiguration GetApiConfiguration(IConfiguration configuration, string sectionName)
        {
            IConfigurationSection apiConfiguration = configuration.GetSection(sectionName);
            
            Guard.IsNotNull(apiConfiguration, sectionName, $"Missing configuration section {sectionName}");
            
            return new ApiConfiguration(apiConfiguration["ApiEndpoint"],
                apiConfiguration["ApiKey"]);
        }

        public string BlobStorageConnectionString { get; }
        
        public EndToEndTestSettings EndToEndTestSettingsSettings { get; }
        
        public ApiConfiguration JobsConfiguration { get; }
        
        public ApiConfiguration PublishingConfiguration { get; }
    }
}