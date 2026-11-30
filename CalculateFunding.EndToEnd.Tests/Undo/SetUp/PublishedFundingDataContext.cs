namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class PublishedFundingDataContext : NoneVersionedDataContext
    {
        public PublishedFundingDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string blobStoreUri)
            : base(cosmosDatabaseName, 
                cosmosAuthKey, 
                cosmosUri, 
                "publishedfunding", 
                blobStoreUri, 
                "publishedfunding", 
                "publishedfunding_template")
        {
        }
    }
}