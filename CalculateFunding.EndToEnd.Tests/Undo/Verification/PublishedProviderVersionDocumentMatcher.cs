namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public class PublishedProviderVersionDocumentMatcher : VersionedDocumentMatcher
    {
        public PublishedProviderVersionDocumentMatcher(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string blobStoreUri)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                "publishedfunding",
                blobStoreUri,
                "publishedproviderversions",
                "publishedproviderversion_template")
        {
        }
    }
}