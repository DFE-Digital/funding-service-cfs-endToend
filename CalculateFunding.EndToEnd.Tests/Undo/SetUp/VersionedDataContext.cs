using System;
using System.Text.Json;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public abstract class VersionedDataContext : CosmosBulkDataContext
    {
        protected VersionedDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string cosmosCollectionName, string blobStoreUri,
            string blobContainerName, string templateResourceName)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                cosmosCollectionName,
                blobStoreUri,
                blobContainerName,
                templateResourceName,
                true)
        {
        }

        protected override string GetBlobName(JsonDocument document)
        {
            if (!document.RootElement.TryGetProperty("content", out JsonElement content))
            {
                throw new InvalidOperationException("Did not locate document content to extract blobName");
            }

            return content.TryGetProperty("fundingId", out JsonElement fundingId)
                ? fundingId.GetString()
                : throw new InvalidOperationException("Did not locate document content.current.fundingId to extract blobName");
        }
    }
}