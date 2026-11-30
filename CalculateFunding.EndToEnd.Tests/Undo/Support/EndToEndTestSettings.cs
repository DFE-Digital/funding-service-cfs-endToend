namespace CalculateFunding.EndToEnd.Tests.Undo.Support
{
    public class EndToEndTestSettings
    {
        public EndToEndTestSettings(string authKey, string uri, string databaseName)
        {
            AuthKey = authKey;
            Uri = uri;
            DatabaseName = databaseName;
        }

        public string AuthKey { get; }
            
        public string Uri { get; }
            
        public string DatabaseName { get; }
    }

    public class ApiConfiguration
    {
        public ApiConfiguration(string uri,
            string apiKey)
        {
            Uri = uri;
            ApiKey = apiKey;
        }

        public string Uri { get; }
        
        public string ApiKey { get; }
    }
}