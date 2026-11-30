using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Support;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class UndoTestRunDataContext : IDisposable
    {
        private readonly PublishedFundingDataContext _publishedFunding;
        private readonly PublishedFundingVersionDataContext _publishedFundingVersions;
        private readonly PublishedProviderDataContext _publishedProviders;
        private readonly PublishedProviderVersionDataContext _publishedProviderVersions;

        private  string _periodName;
        private string _specificationId;

        public UndoTestRunDataContext(string cosmosDatabaseName, string cosmosAuthKey, string cosmosUri, string blobStoreUri)
        {
            _publishedFunding = new PublishedFundingDataContext(cosmosDatabaseName, cosmosAuthKey, cosmosUri, blobStoreUri);
            _publishedFundingVersions = new PublishedFundingVersionDataContext(cosmosDatabaseName, cosmosAuthKey, cosmosUri, blobStoreUri);
            _publishedProviders = new PublishedProviderDataContext(cosmosDatabaseName, cosmosAuthKey, cosmosUri, blobStoreUri);
            _publishedProviderVersions = new PublishedProviderVersionDataContext(cosmosDatabaseName, cosmosAuthKey, cosmosUri, blobStoreUri);
        }

        public async Task SetUp(UndoTestRun testRun)
        {
            Guard.IsNotNull(testRun?.CorrelationIds, nameof(testRun.CorrelationIds));

            _specificationId = testRun.SpecificationId;
            _periodName = testRun.PeriodName;
            
            foreach (CorrelationIdData correlationId in testRun.CorrelationIds
                .OrderBy(_ => _.CorrelationId))
            {
                Task[] setupTasks = new []
                {
                    SetupPublishedProviders(correlationId),
                    SetUpPublishedFunding(correlationId),
                    SetupPublishedFundingVersions(correlationId),
                    SetupPublishedProviderVersions(correlationId),
                };

                await TaskHelper.WhenAllAndThrow(setupTasks);
            }
        }

        private async Task SetUpPublishedFunding(CorrelationIdData correlationIdData)
        {
            await CreateContextData(_publishedFunding,
                correlationIdData.CorrelationId,
                correlationIdData.PublishedFunding);
        }

        private async Task SetupPublishedFundingVersions(CorrelationIdData correlationIdData)
        {
            await CreateContextData(_publishedFundingVersions,
                correlationIdData.CorrelationId,
                correlationIdData.PublishedFundingVersions);     
        }

        private async Task SetupPublishedProviders(CorrelationIdData correlationIdData)
        {
            await CreateContextData(_publishedProviders,
                correlationIdData.CorrelationId,
                correlationIdData.PublishedProviders);        
        }

        private async Task SetupPublishedProviderVersions(CorrelationIdData correlationIdData)
        {
            await CreateContextData(_publishedProviderVersions,
                correlationIdData.CorrelationId,
                correlationIdData.PublishedProviderVersions);           
        }

        private async Task CreateContextData(CosmosBulkDataContext context, 
            string correlationId, 
            IEnumerable<DocumentData> documents)
        {
            if (documents == null)
            {
                return;
            }
            
            await context.CreateContextData(correlationId,
                _specificationId,
                _periodName,
                documents);
        }

        public void Dispose()
        {
            _publishedFunding?.Dispose();
            _publishedFundingVersions?.Dispose();
            _publishedProviders?.Dispose();
            _publishedProviderVersions?.Dispose();
        }
    }
}