using System;
using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;
using FormatWith;
using Microsoft.Azure.Cosmos;
using Newtonsoft.Json.Linq;

namespace CalculateFunding.EndToEnd.Tests.Undo.Data
{
    public abstract class DataSource : IDisposable
    {
        protected readonly Container CosmosContainer;
        protected readonly BlobContainerClient BlobContainerClient;

        private readonly CosmosClient _cosmosClient;

        private string _documentTemplate;
        private readonly string _templateFileName;

        protected DataSource(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string cosmosCollectionName,
            string blobStoreUri,
            string blobContainerName,
            string templateResourceName)
        {
            Guard.IsNotEmptyOrWhiteSpace(cosmosDatabaseName, nameof(cosmosDatabaseName));
            Guard.IsNotEmptyOrWhiteSpace(cosmosUri, nameof(cosmosUri));
            Guard.IsNotEmptyOrWhiteSpace(cosmosCollectionName, nameof(cosmosCollectionName));
            Guard.IsNotEmptyOrWhiteSpace(cosmosAuthKey, nameof(cosmosAuthKey));
            Guard.IsNotEmptyOrWhiteSpace(blobStoreUri, nameof(blobStoreUri));
            Guard.IsNotEmptyOrWhiteSpace(blobContainerName, nameof(blobContainerName));

            _templateFileName = $"{templateResourceName}.json";

            _cosmosClient = new CosmosClient(cosmosUri,
                cosmosAuthKey,
                new CosmosClientOptions
                {
                    AllowBulkExecution = true
                });
            CosmosContainer = _cosmosClient.GetDatabase(cosmosDatabaseName)
                .GetContainer(cosmosCollectionName);

            BlobServiceClient blobServiceClient = new BlobServiceClient(blobStoreUri);

            BlobContainerClient = blobServiceClient.GetBlobContainerClient(blobContainerName);

            LoadEmbeddedTemplate()
                .Wait();
        }

        private async Task LoadEmbeddedTemplate()
        {
            _documentTemplate = await _templateFileName.GetEmbeddedResourceFileContents();
        }

        protected JsonElement GetElement(JsonElement element,
            string name) =>
            element.TryGetProperty(name, out JsonElement property)
                ? property
                : throw new InvalidOperationException($"Did not locate element {name}");

        protected string GetId(JsonElement document) => GetElement(document, "id")
            .GetString();

        protected bool GetDeletedFlag(JsonElement document) => GetElement(document, "deleted")
            .GetBoolean();
        
        protected string GetPartitionKey(JsonDocument document) => GetPartitionKey(GetContent(document));

        protected string GetPartitionKey(JsonElement content) => GetElement(content, "partitionKey")
            .GetString();

        private JsonElement GetContent(JsonDocument document) => GetContent(document.RootElement);

        protected JsonElement GetContent(JsonElement root) => GetElement(root, "content");

        protected string GetDocumentFromTemplate(string correlationId,
            string specificationId,
            string periodName,
            ProviderIdentity providerIdentity,
            DocumentVersion version,
            string now,
            string status = "Approved") =>
            _documentTemplate.FormatWith(new
                {
                    CORRELATIONID = correlationId,
                    SPECIFICATIONID = specificationId,
                    PERIODNAME = periodName,
                    PROVIDERID = providerIdentity.Id,
                    ORGANISATIONGROUPID = providerIdentity.OrganisationCode,
                    MAJOR = version?.Major.ToString() ?? "0",
                    MINOR = version?.Minor.ToString() ?? "0",
                    VERSION = version?.Version.ToString() ?? "0",
                    NOW = now,
                    STATUS = status
                },
                MissingKeyBehaviour.ReplaceWithFallback,
                "MISSING",
                '<',
                '>');

        protected void TraceInformation(string message) => Trace.TraceInformation(FormatMessage(message));

        protected void TraceError(Exception error,
            string message) => Trace.TraceError(FormatMessage($"{message}\n{error}"));

        private string FormatMessage(string message) => $"[{NewUtcNowJsonString()}]{GetType().Name}: {message}";

        protected static JsonDocument ParseJsonDocument(string document) => JsonDocument.Parse(document);

        protected string NewUtcNowJsonString() => DateTime.UtcNow.ToString("O");

        public async Task<JsonDocument> GetDocumentById(string id,
            string partitionKey)
        {
            try
            {
                JObject response = await CosmosContainer.ReadItemAsync<JObject>(id, new PartitionKey(partitionKey));

                return JsonDocument.Parse(response.ToString());
            }
            catch (CosmosException e) when (e.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public void Dispose()
        {
            PerformExtraCleanUp();

            _cosmosClient?.Dispose();
        }

        protected virtual void PerformExtraCleanUp()
        {
        }
    }
}