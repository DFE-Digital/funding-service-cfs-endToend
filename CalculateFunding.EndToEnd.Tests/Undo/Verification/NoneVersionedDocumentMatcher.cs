using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;

namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public abstract class NoneVersionedDocumentMatcher : DocumentMatcher
    {
        protected NoneVersionedDocumentMatcher(string cosmosDatabaseName,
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

            bool iSoftDeleted = expectedDocument.SoftDeleted;
            bool isHardDeleted = expectedDocument.HardDeleted;

            await CheckCosmosDocument(expectedDocument, root, iSoftDeleted, isHardDeleted, mismatches);
        }
        
        protected override void MakeExtraChecks(VerificationDocumentData expectedDocument,
            ConcurrentBag<string> mismatches,
            JsonElement content,
            string id)
        {
            DocumentVersion currentVersion = GetCurrentVersion(content);
            DocumentVersion expectedCurrentVersion = expectedDocument.Current;
            
            Guard.IsNotNull(expectedCurrentVersion, nameof(expectedCurrentVersion));

            if (currentVersion.Major != expectedCurrentVersion.Major)
            {
                mismatches.Add($"Document {id} should have content.current.major at {expectedCurrentVersion.Major} but was {currentVersion.Major}");
            }

            if (currentVersion.Minor != expectedCurrentVersion.Minor)
            {
                mismatches.Add($"Document {id} should have content.current.minor at {expectedCurrentVersion.Minor} but was {currentVersion.Minor}");
            }
        }
    }
}