using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;

namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public abstract class VersionedDocumentMatcher : DocumentMatcher
    {
        protected VersionedDocumentMatcher(string cosmosDatabaseName,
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

        protected override async Task CheckExpectedDocument(string periodName,
            VerificationDocumentData expectedDocument,
            ConcurrentBag<string> mismatches)
        {
            JsonDocument jsonDocument = ParseJsonDocument(GetDocumentFromTemplate(MISSING,
                MISSING,
                periodName,
                expectedDocument.Provider,
                expectedDocument.Version,
                MISSING));

            JsonElement root = jsonDocument.RootElement;
            JsonElement content = GetContent(root);

            bool iSoftDeleted = expectedDocument.SoftDeleted;
            bool isHardDeleted = expectedDocument.HardDeleted;
            bool blobShouldExist = !isHardDeleted && !iSoftDeleted;

            Task[] checkTasks =
            {
                CheckBlob(GetBlobName(content), blobShouldExist, mismatches),
                CheckCosmosDocument(expectedDocument, root, iSoftDeleted, isHardDeleted, mismatches)
            };

            await TaskHelper.WhenAllAndThrow(checkTasks);
        }
    }
}