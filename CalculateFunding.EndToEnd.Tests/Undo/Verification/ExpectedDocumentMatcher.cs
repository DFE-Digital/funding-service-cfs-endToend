using System.Collections.Concurrent;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;

namespace CalculateFunding.EndToEnd.Tests.Undo.Verification
{
    public class ExpectedDocumentMatcher
    {
        private readonly PublishedFundingDocumentMatcher _publishedFundingDocumentMatcher;
        private readonly PublishedFundingVersionDocumentMatcher _publishedFundingVersionDocumentMatcher;
        private readonly PublishedProviderDocumentMatcher _publishedProviderDocumentMatcher;
        private readonly PublishedProviderVersionDocumentMatcher _publishedProviderVersionDocumentMatcher;

        public ExpectedDocumentMatcher(string cosmosDatabaseName,
            string cosmosAuthKey,
            string cosmosUri,
            string blobStoreUri)
        {
            _publishedFundingDocumentMatcher = new PublishedFundingDocumentMatcher(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                blobStoreUri);
            _publishedFundingVersionDocumentMatcher = new PublishedFundingVersionDocumentMatcher(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                blobStoreUri);
            _publishedProviderDocumentMatcher = new PublishedProviderDocumentMatcher(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                blobStoreUri);
            _publishedProviderVersionDocumentMatcher = new PublishedProviderVersionDocumentMatcher(cosmosDatabaseName,
                cosmosUri,
                cosmosAuthKey,
                blobStoreUri);
        }

        public async Task<(bool match, string[] mismatches)> DocumentsShouldMatch(string periodName,
            ExpectedDocumentData expectedDocumentData)
        {
            ConcurrentBag<string> mismatches = new ConcurrentBag<string>();

            Task[] matcherTasks =
            {
                _publishedFundingDocumentMatcher.DetectMismatches(periodName,
                    expectedDocumentData.PublishedFunding,
                    mismatches),
                _publishedFundingVersionDocumentMatcher.DetectMismatches(periodName,
                    expectedDocumentData.PublishedFundingVersions,
                    mismatches),
                _publishedProviderDocumentMatcher.DetectMismatches(periodName,
                    expectedDocumentData.PublishedProviders,
                    mismatches),
                _publishedProviderVersionDocumentMatcher.DetectMismatches(periodName,
                    expectedDocumentData.PublishedProviderVersions,
                    mismatches)
            };

            await TaskHelper.WhenAllAndThrow(matcherTasks);

            return (mismatches.IsEmpty, mismatches.ToArray());
        }
    }
}