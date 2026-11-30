using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Blobs.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.Data;
using Microsoft.Azure.Cosmos;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public abstract class CosmosBulkDataContext : DataSource
    {
        private readonly bool _createBlobStoreCopies;

        private readonly List<DocumentIdentities> _importedDocuments
            = new List<DocumentIdentities>();

        protected CosmosBulkDataContext(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string cosmosCollectionName,
            string blobStoreUri,
            string blobContainerName,
            string templateResourceName,
            bool createBlobStoreCopies = false)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                cosmosCollectionName,
                blobStoreUri,
                blobContainerName,
                templateResourceName)
        {
            _createBlobStoreCopies = createBlobStoreCopies;
        }

        public async Task CreateContextData(string correlationId,
            string specificationId,
            string periodName,
            IEnumerable<DocumentData> documents)
        {
            int count = documents.Count();
            
            List<ImportStream> temporaryDocuments = new List<ImportStream>(count);
            List<DocumentIdentities> batchIdentities = new List<DocumentIdentities>(count);

            string now = NewUtcNowJsonString();

            foreach (DocumentData documentData in documents)
            {
                string document = GetDocumentFromTemplate(correlationId, 
                    specificationId, 
                    periodName, 
                    documentData.Provider, 
                    documentData.Version, 
                    now,
                    documentData.Status.ToString());
                
                JsonDocument jsonDocument = ParseJsonDocument(document);

                string documentId = GetDocumentId(jsonDocument);
                string blobName = GetBlobName(jsonDocument);
                string partitionKey = GetPartitionKey(jsonDocument);

                DocumentIdentities documentIdentities = new DocumentIdentities(documentId, blobName, partitionKey);
                
                _importedDocuments.Add(documentIdentities);
                batchIdentities.Add(documentIdentities);
                temporaryDocuments.Add(new ImportStream(new MemoryStream(document.AsUTF8Bytes()), partitionKey, blobName));
            }

            await RemoveData(batchIdentities);
            await InsertContextData(temporaryDocuments);
        }

        protected override void PerformExtraCleanUp()
        {
            RemoveContextData()
                .Wait();
        }

        private string GetDocumentId(JsonDocument document) =>
            document.RootElement.TryGetProperty("id", out JsonElement id)
                ? id.GetString()
                : throw new InvalidOperationException("Didn't locate Id property on json document");

        protected virtual string GetBlobName(JsonDocument document) => "N/A";

        private async Task InsertContextData(IEnumerable<ImportStream> documents)
        {
            try
            {
                List<Task> importTasks = new List<Task>(documents.Count());

                TaskFactory taskFactory = Task.Factory;

                foreach (ImportStream importStream in documents)
                {
                    importTasks.Add(taskFactory.StartNew(() =>
                    {
                        MemoryStream cosmosStream = new MemoryStream((int) importStream.Stream.Length);
                        importStream.Stream.CopyToAsync(cosmosStream)
                            .Wait();
                        importStream.Stream.Position = 0;

                        Task[] tasks =
                        {
                            taskFactory.StartNew(() =>
                            {
                                ResponseMessage cosmosResponse = CosmosContainer.CreateItemStreamAsync(cosmosStream, importStream.PartitionKey)
                                    .GetAwaiter()
                                    .GetResult();

                                TraceInformation(cosmosResponse.IsSuccessStatusCode
                                    ? $"Inserted document {importStream.PartitionKey}"
                                    : $"Failed to insert document {importStream.PartitionKey}");
                            }, TaskCreationOptions.AttachedToParent),
                            taskFactory.StartNew(() =>
                            {
                                if (!_createBlobStoreCopies)
                                {
                                    importStream.Stream.Dispose();

                                    return;
                                }

                                BlobContentInfo blobInfo = BlobContainerClient.UploadBlobAsync(importStream.BlobName, importStream.Stream)
                                    .GetAwaiter()
                                    .GetResult();

                                importStream.Stream.Dispose();

                                TraceInformation(blobInfo != null
                                    ? $"Inserted json document to blob store for {importStream.BlobName}"
                                    : $"Failed to insert json document to blob store for {importStream.BlobName}");
                            }, TaskCreationOptions.AttachedToParent)
                        };

                        TaskHelper.WhenAllAndThrow(tasks)
                            .Wait();
                    }, TaskCreationOptions.AttachedToParent));
                }

                await TaskHelper.WhenAllAndThrow(importTasks);
            }
            catch (Exception e)
            {
                TraceError(e, "Unable to create context data");

                throw;
            }
        }

        private async Task RemoveContextData()
        {
            try
            {
                await RemoveData(_importedDocuments);
            }
            catch (Exception e)
            {
                TraceError(e, "Unable to create context data");

                throw;
            }
        }

        private async Task RemoveData(List<DocumentIdentities> documentIdentities)
        {
            List<Task> deleteTasks = new List<Task>(documentIdentities.Count);

            TaskFactory taskFactory = Task.Factory;

            foreach (DocumentIdentities document in documentIdentities)
            {
                deleteTasks.Add(taskFactory.StartNew(() =>
                    {
                        Task[] tasks =
                        {
                            taskFactory.StartNew(() =>
                                {
                                    ResponseMessage cosmosResponse = CosmosContainer.DeleteItemStreamAsync(document.CosmosId,
                                            new PartitionKey(document.PartitionKey))
                                        .GetAwaiter()
                                        .GetResult();

                                    TraceInformation(cosmosResponse.IsSuccessStatusCode
                                        ? $"Deleted cosmos document {document.CosmosId}"
                                        : $"Failed to delete cosmos document {document.CosmosId}");
                                },
                                TaskCreationOptions.AttachedToParent),
                            taskFactory.StartNew(() =>
                                {
                                    if (!_createBlobStoreCopies)
                                    {
                                        return;
                                    }

                                    Azure.Response<bool> blobResponse = BlobContainerClient.DeleteBlobIfExistsAsync(document.BlobName)
                                        .GetAwaiter()
                                        .GetResult();

                                    TraceInformation(blobResponse.Value
                                        ? $"Deleted blob store json document {document.BlobName}"
                                        : $"Failed to delete blob store json document {document.BlobName}");
                                },
                                TaskCreationOptions.AttachedToParent)
                        };

                        TaskHelper.WhenAllAndThrow(tasks)
                            .Wait();
                    },
                    TaskCreationOptions.AttachedToParent));
            }

            await TaskHelper.WhenAllAndThrow(deleteTasks);
        }
    }
}