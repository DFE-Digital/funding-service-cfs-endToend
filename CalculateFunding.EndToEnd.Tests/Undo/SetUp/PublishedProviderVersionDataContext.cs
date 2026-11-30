namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class PublishedProviderVersionDataContext : VersionedDataContext
    {
        public PublishedProviderVersionDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string blobStoreUri)
            : base(cosmosDatabaseName, 
                cosmosAuthKey, 
                cosmosUri, 
                "publishedfunding", 
                blobStoreUri, 
                "publishedproviderversions", 
                "publishedproviderversion_template")
        {
        }
    }
}