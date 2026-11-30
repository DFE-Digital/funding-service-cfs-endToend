using System.Collections.Concurrent;
using System.Text.Json;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;

namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public class PublishedProviderDocumentMatcher : NoneVersionedDocumentMatcher
    {
        public PublishedProviderDocumentMatcher(string cosmosDatabaseName,
            string cosmosUri,
            string cosmosAuthKey,
            string blobStoreUri)
            : base(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                "publishedfunding",
                blobStoreUri,
                "publishedproviderversions",
                "publishedprovider_template")
        {
        }

        protected override void MakeExtraChecks(VerificationDocumentData expectedDocument,
            ConcurrentBag<string> mismatches,
            JsonElement content,
            string id)
        {
            base.MakeExtraChecks(expectedDocument, mismatches, content, id);

            DocumentVersion releasedVersion = GetReleasedVersion(content);
            DocumentVersion expectedReleasedVersion = expectedDocument.Released;

            if (expectedReleasedVersion == null && releasedVersion != null)
            {
                mismatches.Add($"Document {id} should not have a released version but has {releasedVersion.Major}.{releasedVersion.Minor}");
            }

            if (releasedVersion == null && expectedReleasedVersion != null)
            {
                mismatches.Add($"Document {id} should have released version {expectedReleasedVersion.Major}.{expectedReleasedVersion.Minor} but has nothing");
            }

            if (releasedVersion == null || expectedReleasedVersion == null)
            {
                return;
            }
            
            if (releasedVersion.Major != expectedReleasedVersion.Major)
            {
                mismatches.Add($"Document {id} should have content.released.major at {expectedReleasedVersion.Major} but was {releasedVersion.Major}");
            }

            if (releasedVersion.Minor != expectedReleasedVersion.Minor)
            {
                mismatches.Add($"Document {id} should have content.released.minor at {expectedReleasedVersion.Minor} but was {releasedVersion.Minor}");
            }
        }
    }
}