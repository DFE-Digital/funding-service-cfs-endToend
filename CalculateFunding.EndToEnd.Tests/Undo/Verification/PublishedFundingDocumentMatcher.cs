namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public class PublishedFundingDocumentMatcher : NoneVersionedDocumentMatcher
    {
        public PublishedFundingDocumentMatcher(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string blobStoreUri)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                "publishedfunding",
                blobStoreUri,
                "publishedfunding",
                "publishedfunding_template")
        {
        }
    }
}