using System.Collections.Generic;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Jobs;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.SetUp;
using CalculateFunding.EndToEnd.Tests.Undo.Support;
using CalculateFunding.EndToEnd.Tests.Undo.Verification;
using CalculateFunding.EndToEnd.TestSupport.Enums;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests.Undo
{
    [TestClass]
    [Ignore("The way undo works has been changed. These should probably be brought into line")]
    public class UndoEndToEnd
    {
        private static string _cosmosUri;
        private static string _cosmosAuthKey;
        private static string _cosmosDatabaseName;
        private static string _blobStoreUri;
        private static  string _jobsBaseUri;
        private static  string _jobsApiKey;
        private static  string _undoBaseUri;
        private static  string _publishingApiKey;
        
        private UndoTestRunDataContext _dataContext;
        private ExpectedDocumentMatcher _documentMatcher;
        private BackEndProxy _backEndProxy;

        [ClassInitialize]
        public static void FixtureSetUp(TestContext testContext)
        {
            EndToEndTestConfiguration configuration = ConfigurationSetUp
                .CreateConfiguration();
            
            EndToEndTestSettings endToEndTestSettingsSettings = configuration
                .EndToEndTestSettingsSettings;
            
            _cosmosUri = endToEndTestSettingsSettings.Uri;
            _cosmosAuthKey = endToEndTestSettingsSettings.AuthKey;
            _cosmosDatabaseName = endToEndTestSettingsSettings.DatabaseName;
            _blobStoreUri = configuration.BlobStorageConnectionString;

            ApiConfiguration jobsConfiguration = configuration.JobsConfiguration;
            
            _jobsBaseUri = jobsConfiguration.Uri;
            _jobsApiKey = jobsConfiguration.ApiKey;

            ApiConfiguration publishingConfiguration = configuration.PublishingConfiguration;

            _undoBaseUri = publishingConfiguration.Uri;
            _publishingApiKey = publishingConfiguration.ApiKey;
        }
        
        [TestInitialize]
        public void SetUp()
        {
            _dataContext = new UndoTestRunDataContext(_cosmosDatabaseName,
                _cosmosAuthKey,
                _cosmosUri, 
                _blobStoreUri);
            
            _backEndProxy = new BackEndProxy(
                _jobsBaseUri, 
                _undoBaseUri, 
                _publishingApiKey, 
                _jobsApiKey);
            
            _documentMatcher = new ExpectedDocumentMatcher(_cosmosDatabaseName,
                _cosmosAuthKey,
                _cosmosUri,
                _blobStoreUri);
        }

        [TestCleanup]
        public void TearDown()
        {
            _dataContext.Dispose();
        }
        
        [TestMethod]
        [DynamicData(nameof(UndoTestRuns), DynamicDataSourceType.Method)]
        public async Task UndoPublishedFundingJob(string testRunName,
            UndoTestRun testRun)
        {
            await GivenTheFundingDocuments(testRun);
            
            string jobId = await WhenTheUndoJobIsRun(testRun.ForCorrelationId, testRun.IsHardDelete);

            jobId
                .Should()
                .NotBeNullOrEmpty();
            
            await Wait.Until(() => TheJobSucceeds(jobId),
                "The undo job didn't complete in the expected time",
                90);

            await ThenTheFundingDocumentsShouldMatch(testRun);
        }

        private async Task ThenTheFundingDocumentsShouldMatch(UndoTestRun testRun)
        {
            (bool match, string[] mismatches) matchResults =  await _documentMatcher.DocumentsShouldMatch(testRun.PeriodName, 
                testRun.ExpectedDocuments);

            if (matchResults.match)
            {
                return;
            }
            
            Assert.Fail(matchResults.mismatches.Join());
        }
        
        private async Task<string> WhenTheUndoJobIsRun(string forCorrelationId,
            bool isHardDelete)
        {
            return await _backEndProxy.CreateUndoJob(forCorrelationId,
                isHardDelete);
        }

        private async Task<bool> TheJobSucceeds(string jobId)
        {
            Job job = await _backEndProxy.GetJob(jobId);
            
            Guard.IsNotNull(job, nameof(job), $"Expected to locate a job for Id {job}");

            return job.RunningStatus == RunningStatus.Completed && 
                   job.CompletionStatus == CompletionStatus.Succeeded;
        }

        private async Task GivenTheFundingDocuments(UndoTestRun testRun)
        {
            await _dataContext.SetUp(testRun);
        }

        private static IEnumerable<object[]> UndoTestRuns()
        {
            yield return new object[] { "Hard delete", GetTestRun("testrun_hard_delete.json") };
            yield return new object[] { "Soft delete", GetTestRun("testrun_soft_delete.json") };
        }

        private static UndoTestRun GetTestRun(string fileName)
        {
            string testRun = fileName.GetEmbeddedResourceFileContents()
                .GetAwaiter()
                .GetResult();
            
            return testRun.AsPoco<UndoTestRun>();
        }
    }
}