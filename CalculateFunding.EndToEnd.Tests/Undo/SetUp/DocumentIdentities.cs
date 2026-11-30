namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public readonly struct DocumentIdentities
    {
        public DocumentIdentities(string cosmosId, string blobName, string partitionKey)
        {
            CosmosId = cosmosId;
            BlobName = blobName;
            PartitionKey = partitionKey;
        }

        public string CosmosId { get; }
        
        public string PartitionKey { get; }

        public string BlobName { get; }
    }
}