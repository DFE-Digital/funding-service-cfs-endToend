using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.Data;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;

namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public abstract class DocumentMatcher : DataSource
    {
        protected const string MISSING = nameof(MISSING);

        protected DocumentMatcher(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string cosmosCollectionName,
            string blobStoreUri,
            string blobContainerName,
            string templateResourceName)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                cosmosCollectionName,
                blobStoreUri,
                blobContainerName,
                templateResourceName)
        { 
        }

        public async Task DetectMismatches(string periodName,
            IEnumerable<VerificationDocumentData> expectedDocuments,
            ConcurrentBag<string> mismatches)
        {
            try
            {
                await TaskHelper.WhenAllAndThrow(expectedDocuments.Select(expectedDocument => CheckExpectedDocument(periodName,
                    expectedDocument,
                    mismatches)).ToArray());
            }
            catch (Exception e)
            {
                TraceError(e, "Unable to complete document matching");

                throw;
            }
        }

        protected async Task CheckBlob(string blobName,
            bool shouldExist,
            ConcurrentBag<string> mismatches)
        {
            BlobClient blobClient = BlobContainerClient.GetBlobClient(blobName);

            bool exists = await blobClient.ExistsAsync();

            if (shouldExist != exists)
            {
                mismatches.Add($"Expected blob document {blobName} {(shouldExist ? "to exist" : "not to exist")}");
            }
        }

        protected abstract Task CheckExpectedDocument(string periodName,
            VerificationDocumentData expectedDocument,
            ConcurrentBag<string> mismatches);

        protected string GetBlobName(JsonElement content) =>
            content.TryGetProperty("fundingId", out JsonElement fundingId)
                ? fundingId.GetString()
                : throw new InvalidOperationException("Did not locate document content.current.fundingId to extract blobName");

        protected DocumentVersion GetCurrentVersion(JsonElement content) 
            => GetDocumentVersion(GetElement(content, "current"));

        protected DocumentVersion GetReleasedVersion(JsonElement content) 
            => content.TryGetProperty("released", out JsonElement released) &&
                released.ValueKind != JsonValueKind.Null ? 
                GetDocumentVersion(released) : 
                null;

        private DocumentVersion GetDocumentVersion(JsonElement element)
        {
            return new DocumentVersion
            {
                Major = GetMajorVersion(element),
                Minor = GetMinorVersion(element),
                Version = GetVersion(element)
            };    
        }

        protected virtual async Task CheckCosmosDocument(VerificationDocumentData expectedDocument,
            JsonElement root,
            bool isSoftDelete,
            bool isHardDelete,
            ConcurrentBag<string> mismatches)
        {
            JsonElement expectedContent = GetContent(root);

            string id = GetId(root);
            string partitionId = GetPartitionKey(expectedContent);

            JsonDocument latestCosmosDocument = await GetDocumentById(id, partitionId);

            if (isHardDelete && latestCosmosDocument != null)
            {
                mismatches.Add($"Document {id} should have been hard deleted");
            }

            if (latestCosmosDocument == null && !isHardDelete)
            {
                mismatches.Add($"Document {id} should not have been hard deleted");
            }

            if (isHardDelete || latestCosmosDocument == null)
            {
                return;
            }

            JsonElement latestRoot = latestCosmosDocument.RootElement;

            bool deleted = GetDeletedFlag(latestRoot);

            if (isSoftDelete != deleted)
            {
                mismatches.Add($"Document {id} should {(isSoftDelete ? "have" : "have not")} been soft delete but deleted flag was {deleted}");
            }

            if (isSoftDelete)
            {
                return;
            }

            JsonElement latestContent = GetContent(latestRoot);
            
            MakeExtraChecks(expectedDocument, mismatches, latestContent, id);
        }

        protected virtual void MakeExtraChecks(VerificationDocumentData expectedDocument,
            ConcurrentBag<string> mismatches,
            JsonElement content,
            string id)
        {
        }

        private int GetMajorVersion(JsonElement current) =>
            GetIntProperty(current, "majorVersion", "majorVersion");

        private int GetMinorVersion(JsonElement current) =>
            GetIntProperty(current, "minorVersion", "minorVersion");
        
        private int GetVersion(JsonElement current) =>
            GetIntProperty(current, "version", "version");

        private int GetIntProperty(JsonElement element,
            string name,
            string path) =>
            element.TryGetProperty(name, out JsonElement property)
                ? property.GetInt16()
                : throw new InvalidOperationException($"Did not locate document {path}");
    }
}