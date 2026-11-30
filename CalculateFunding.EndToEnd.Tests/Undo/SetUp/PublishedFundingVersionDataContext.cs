namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class PublishedFundingVersionDataContext : VersionedDataContext
    {
        public PublishedFundingVersionDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string blobStoreUri)
            : base(cosmosDatabaseName, 
                cosmosAuthKey, 
                cosmosUri, 
                "publishedfunding", 
                blobStoreUri, 
                "publishedfunding", 
                "publishedfundingversion_template")
        {
        }
    }
}