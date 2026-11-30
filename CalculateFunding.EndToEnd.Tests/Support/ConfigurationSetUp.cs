using CalculateFunding.EndToEnd.Tests.Undo.Support;
using Microsoft.Extensions.Configuration;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class ConfigurationSetUp
    {
        private const string BackEndSecretsKey = "df0d69d5-a6db-4598-909f-262fc39cb8c8";
        
        public static EndToEndTestConfiguration CreateConfiguration()
        {         
#if DEBUG
            string appSettings = "appsettings.Development.json";
#else
           string appSettings = "appsettings.json";
#endif

            return new EndToEndTestConfiguration(new ConfigurationBuilder()
                .AddJsonFile(appSettings)
                .AddUserSecrets(BackEndSecretsKey)
                .AddEnvironmentVariables()
                .Build());
        }       
    }
}