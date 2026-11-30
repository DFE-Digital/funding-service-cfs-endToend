namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public abstract class NoneVersionedDataContext : CosmosBulkDataContext
    {
        protected NoneVersionedDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string cosmosCollectionName, string blobStoreUri,
            string blobContainerName, string templateResourceName)
            : base( cosmosDatabaseName, cosmosUri, cosmosAuthKey, cosmosCollectionName, blobStoreUri, blobContainerName, templateResourceName)
        {
        }
    }
}