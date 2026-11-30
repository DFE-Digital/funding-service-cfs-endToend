namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public class PublishedFundingVersionDocumentMatcher : VersionedDocumentMatcher
    {
        public PublishedFundingVersionDocumentMatcher(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string blobStoreUri)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                "publishedfunding",
                blobStoreUri,
                "publishedfunding",
                "publishedfundingversion_template")
        {
        }
    }
}