
namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class PublishedProviderDataContext : NoneVersionedDataContext
    {
        public PublishedProviderDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string blobStoreUri)
            : base(cosmosDatabaseName, 
                cosmosAuthKey, 
                cosmosUri, 
                "publishedfunding", 
                blobStoreUri, 
                "publishedproviderversions",
                "publishedprovider_template")
        {
        }
    }
}