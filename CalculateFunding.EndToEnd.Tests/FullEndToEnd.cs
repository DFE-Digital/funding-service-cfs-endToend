using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.Common.ApiClient.Publishing.Models;
using CalculateFunding.Common.ApiClient.Results.Models;
using CalculateFunding.Common.ApiClient.Specifications.Models;
using CalculateFunding.EndToEnd.Tests.Jobs;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.Tests.Undo.Support;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using CalculateFunding.EndToEnd.TestSupport.RequestModels;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using CalculationResult = CalculateFunding.Common.ApiClient.Results.Models.CalculationResult;
using CalculationType = CalculateFunding.Common.ApiClient.Calcs.Models.CalculationType;
using CalculationValueType = CalculateFunding.Common.ApiClient.Calcs.Models.CalculationValueType;
using ProviderResult = CalculateFunding.Common.ApiClient.Results.Models.ProviderResult;

namespace CalculateFunding.EndToEnd.Tests
{
    public abstract class FullEndToEnd
    {
        private const int TwentyMinutes = 60 * 20;
        
        private static string _jobsBaseUri;
        private static string _jobsApiKey;
        private static string _undoBaseUri;
        private static string _publishingApiKey;

        private readonly string _fundingPeriodId;
        private readonly string _fundingPeriodType;
        private readonly string _fundingPeriod;
        private readonly string _fundingStreamId;
        private readonly string _fundingLineCode;
        private readonly string _datasetDefinitionId;
        private readonly string _providerVersionId;
        private readonly string _datasourceFile;
        private string _datasetId = string.Empty;
        private string _datasetFieldName = string.Empty;
        private string _provider = string.Empty;
        private object _expectedValue = null;
        private JobMonitor _jobMonitor;

        protected FullEndToEnd(string fundingPeriodType,
            string fundingPeriod,
            string fundingStreamId,
            string fundingLineCode,
            string providerVersionId,
            string datasetDefinitionId,
            string datasourceFile,
            string datasetFieldName,
            string provider,
            object expectedValue)
        {
            _fundingPeriodId = $"{fundingPeriodType}-{fundingPeriod}";
            _fundingPeriodType = fundingPeriodType;
            _fundingPeriod = fundingPeriod;
            _fundingStreamId = fundingStreamId;
            _fundingLineCode = fundingLineCode;
            _providerVersionId = providerVersionId;
            _datasetDefinitionId = datasetDefinitionId;
            _datasetFieldName = datasetFieldName;
            _provider = provider;
            _expectedValue = expectedValue;
            _datasourceFile = datasourceFile;
        }

        [TestInitialize]
        public async Task TestInitialize()
        {
            TraceInformation($"Starting test initialisation for funding stream {_fundingStreamId}");

            await Setup.SetupFundingConfig(_fundingPeriodId, _fundingPeriodType, _fundingPeriod, _fundingStreamId);

            await Setup.SetupProviderVersion(_providerVersionId, $"{_providerVersionId}.json");

            await Setup.SetupDatasetDefinition(_datasetDefinitionId, $"{_datasetDefinitionId}.yaml");

            //TODO; at the moment there is no monitoring for the job this post request kicks off and its possible that the validation fails leading to a missing dataset further into the test
            //ideally we would fail here instead
            (_datasetId, _) = await Setup.SetupDataset(_datasetDefinitionId, _datasourceFile, $"E2E-{Guid.NewGuid()}", "Dataset End To End", _fundingStreamId);
            
            await Setup.SetupProfilingPattern(_fundingPeriodId, _fundingPeriodType, _fundingStreamId, _fundingLineCode);

            EndToEndTestConfiguration configuration = ConfigurationSetUp
                .CreateConfiguration();

            ApiConfiguration jobsConfiguration = configuration.JobsConfiguration;

            _jobsBaseUri = jobsConfiguration.Uri;
            _jobsApiKey = jobsConfiguration.ApiKey;

            ApiConfiguration publishingConfiguration = configuration.PublishingConfiguration;

            _undoBaseUri = publishingConfiguration.Uri;
            _publishingApiKey = publishingConfiguration.ApiKey;

            _jobMonitor = new JobMonitor(new BackEndProxy(
                _jobsBaseUri,
                _undoBaseUri,
                _publishingApiKey,
                _jobsApiKey));

            TraceInformation($"Completed test initialisation for funding stream {_fundingStreamId}");
        }

        [TestMethod]
        public virtual async Task RunEndToEnd()
        {
            //Create a new spec
            SpecificationSummary newSpecification =
                await CreateSpecification.Create(_fundingStreamId, _fundingPeriodId, _providerVersionId);
            
            string specificationId = newSpecification.Id;
            string specificationName = newSpecification.Name;

            await WaitUntilJobsSucceed(specificationId, JobTypes.CreateSpecificationJob, TwentyMinutes);
            
            //Check new spec is returned from search
            await SearchSpecificationByName.Search(specificationName);
            TraceInformation($"Created specification {specificationId}");

            await CreateAdditionalCalculations(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.CreateInstructAllocationJob, TwentyMinutes, 2);
            TraceInformation($"Created additional calculations for specification {specificationId}");

            await EditTemplateCalculation(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.CreateInstructAllocationJob, TwentyMinutes, 2);
            TraceInformation($"Editted template calculations for specification {specificationId}");

            //Create dataset relationship
            string datasetPrefix = RandomString.Create();
            DefinitionSpecificationRelationship relationship = await CreateDatasetRelationship(datasetPrefix, specificationId, _datasetDefinitionId);
            string relationshipId = relationship.RelationshipId;

            await AssignDatasourceVersion(relationshipId, _datasetId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.MapScopedDatasetJob, TwentyMinutes);
            TraceInformation($"Added and mapped datasource, datasetId: {_datasetId}");

            // create or edit calcs here to add relationship and then assert
            await CreateAdditionalCalculationWithReferencesDataset(datasetPrefix, specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.CreateInstructAllocationJob, TwentyMinutes, 2);
            TraceInformation($"Created additional calculation with reference to dataset");

            //View Provider Results
            ProviderResult firstProviderResult = await ViewProviderResults(specificationId);
            TraceInformation($"Retrieved provider result for provider {firstProviderResult.Provider.Id}");

            //View all the calculation results
            IEnumerable<string> calculationIds = await ViewCalculationResults(firstProviderResult);
            TraceInformation($"Retrieved calculations {string.Join(",", calculationIds)}");

            //Approve all the calculations
            await ApproveAllCalculations(calculationIds);

            //Update specification status
            await UpdateSpecificationStatus(specificationId);

            await RefreshFunding(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.RefreshFundingJob, TwentyMinutes);

            await ApproveFunding(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.ApproveAllProviderFundingJob, TwentyMinutes);

            await ReleaseToChannels(specificationId, new[] { "Statement" });
            await WaitUntilJobsSucceed(specificationId, JobTypes.ReleaseProvidersToChannelsJob, TwentyMinutes);



            await EditTemplateCalculation(specificationId, 4);
            await WaitUntilJobsSucceed(specificationId, JobTypes.CreateInstructAllocationJob, TwentyMinutes, 2);

            //View Provider Results
            firstProviderResult = await ViewProviderResults(specificationId);

            //View all the calculation results
            calculationIds = await ViewCalculationResults(firstProviderResult);

            //Approve all the calculations
            await ApproveAllCalculations(calculationIds);

            await RefreshFunding(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.RefreshFundingJob, TwentyMinutes);

            await ApproveFunding(specificationId);
            await WaitUntilJobsSucceed(specificationId, JobTypes.ApproveAllProviderFundingJob, TwentyMinutes);

            await ReleaseToChannels(specificationId, new[] { "Payment" });
            await WaitUntilJobsSucceed(specificationId, JobTypes.ReleaseProvidersToChannelsJob, TwentyMinutes);

            // Check provider released versions
            IEnumerable<ReleasePublishedProviderTransaction> providerReleasedTransactions = await ViewProviderPublishedTransactions(specificationId, firstProviderResult.Provider.Id,
                2, new string[] { "Statement", "Payment" });

            TraceInformation($"Completed tests for {_fundingStreamId}");
        }

        private Task WaitUntilJobsSucceed(string specificationId,
            string jobType,
            int timeOutSeconds = 90,
            int requiredConditionChecks = 1,
            int recheckConditionsDelayMilliseconds = 2000) =>
                _jobMonitor.WaitUntilJobSucceeds(specificationId,
                    jobType,
                    timeOutSeconds,
                    requiredConditionChecks,
                    recheckConditionsDelayMilliseconds);

        private async Task CreateAdditionalCalculationWithReferencesDataset(string datasetPrefix, string specificationId)
        {
            //Create calc 1
            string calcDatasetName1 = $"{RandomString.Create()} Calculation";
            PreviewRequest previewCalculationRequest1 = CreateModels.PreviewCalculation(specificationId, calcDatasetName1, sourceCode: $"return Datasets.{datasetPrefix}Dataset.{_datasetFieldName}", providerId: _provider);
            TraceInformation($"Previewing calculation for specification: {specificationId} sourceCode: {previewCalculationRequest1.SourceCode} providerId: {_provider}");
            await PreviewCalculation.Preview(previewCalculationRequest1, expectedValue: _expectedValue);
            CalculationCreateModel calc1 = CreateModels.CreateCalculation(specificationId, calcDatasetName1, $"return Datasets.{datasetPrefix}Dataset.{_datasetFieldName}");
            await CreateAdditionalCalculation.Create(specificationId, calc1);
        }

        private async Task CreateAdditionalCalculations(string specificationId)
        {
            //Testing a calc for compiler error
            string calcName = $"{RandomString.Create()} Calculation";
            PreviewRequest previewCalculationRequest = CreateModels.PreviewCalculation(specificationId, calcName, "khjjhk");
            await PreviewCalculation.Preview(previewCalculationRequest, false);

            //Create calc 1
            string calcName1 = $"{RandomString.Create()} Calculation";
            PreviewRequest previewCalculationRequest1 = CreateModels.PreviewCalculation(specificationId, calcName1);
            await PreviewCalculation.Preview(previewCalculationRequest1);
            CalculationCreateModel calc1 = CreateModels.CreateCalculation(specificationId, calcName1);
            await CreateAdditionalCalculation.Create(specificationId, calc1);

            //Create calc 2
            string calcName2 = $"{RandomString.Create()} Calculation";
            string sourceCode = $"dim number as decimal? = 10 \r\n return {calcName1.Replace(" ", string.Empty)}() + number.value";
            PreviewRequest previewCalculationRequest2 = CreateModels.PreviewCalculation(specificationId, calcName2, sourceCode);
            await PreviewCalculation.Preview(previewCalculationRequest2);
            CalculationCreateModel calc2 = CreateModels.CreateCalculation(specificationId, calcName2, sourceCode);
            await CreateAdditionalCalculation.Create(specificationId, calc2);
        }

        private async Task EditTemplateCalculation(string specificationId, int expectedVersion = 2)
        {
            IEnumerable<CalculationMetadata> calculations = await GetCalculationsMetadata.Get(specificationId, true);

            SemaphoreSlim throttler = new SemaphoreSlim(25);

            List<Task> tasks = new List<Task>();

            IEnumerable<CalculationMetadata> allCurrencyCalculations = calculations
                .Where(_ => _.CalculationType == CalculationType.Template && _.ValueType == CalculationValueType.Currency);

            CalculationMetadata finalCalculation = allCurrencyCalculations.Last();

            async Task Action(CalculationMetadata calc,
                bool skipInstruct)
            {
                string calculationId = calc.CalculationId;

                CalculationEditModel calculationEditModel = UpdateModels.EditCalculation(specificationId,
                    calculationId,
                    calc.Name,
                    $"return {new RandomNumberBetween(1, 999)}",
                    calc.ValueType.ToString());

                await Tests.EditTemplateCalculation.Edit(specificationId, calculationId, calculationEditModel, skipInstruct: skipInstruct, expectedVersion: expectedVersion);
            }

            allCurrencyCalculations.SkipLast(1).ToList().ForEach(_ =>
            {
                tasks.Add(
                    Task.Run(async () =>
                    {
                        await throttler.WaitAsync();

                        try
                        {
                            await Action(_, true);
                        }
                        catch (Exception ex)
                        {
                            if (ex is AggregateException exception)
                            {
                                ex = exception.Flatten().InnerExceptions[0];
                            }

                            Debug.WriteLine($"Exception Occurred: {ex.Message}, {ex.InnerException?.Message}, {ex.StackTrace}");
                        }
                        finally
                        {
                            throttler.Release();
                        }
                    })
                );
            });

            await Task.WhenAll(tasks.ToArray());

            await Action(finalCalculation, false);
        }

        private async Task<DefinitionSpecificationRelationship> CreateDatasetRelationship(
            string datasetPrefix,
            string specificationId,
            string datasetDefinitionId)
        {
            CreateDefinitionSpecificationRelationshipModel relationshipModel = CreateModels.CreateDefinitionSpecificationRelationship(datasetPrefix, specificationId, datasetDefinitionId);

            return await CreateDefinitionSpecificationRelationship.Create(relationshipModel);
        }

        private async Task AssignDatasourceVersion(string relationshipId,
            string datasetId)
        {
            AssignDatasourceModel assignRequestModel = UpdateModels.AssignDatasource(relationshipId, datasetId, 1);

            await AssignDataSource.Assign(assignRequestModel);
        }

        private async Task<ProviderResult> ViewProviderResults(string specificationId)
        {
            IEnumerable<ProviderResult> providerResults = await Tests.ViewProviderResults.Get(specificationId);

            return providerResults.First();
        }

        private async Task<IEnumerable<ReleasePublishedProviderTransaction>> ViewProviderPublishedTransactions(string specificationId, string providerId,
            int releasedVersionsCount = 1, string[] releasedVersionChannels = null)
        {
            return await Tests.ViewProviderResults.GetPublishedTransactions(specificationId, providerId, releasedVersionsCount, releasedVersionChannels);
        }

        private async Task<IEnumerable<string>> ViewCalculationResults(ProviderResult providerResult)
        {
            string[] calculationIds = providerResult.CalculationResults?.Select(_ => _.Calculation?.Id).ToArray() ?? new string[0];

            foreach (string calculationId in calculationIds)
            {
                await SearchCalculationResults.Search(calculationId);     
            }
            
            return calculationIds;
        }

        private async Task ApproveAllCalculations(IEnumerable<string> calculationIds)
        {
            foreach (string calculationId in calculationIds)
            {
                await UpdatingStatusOfCalculations.Update(calculationId, "Approved");
            }
        }

        private async Task UpdateSpecificationStatus(string specificationId)
        {
            await Tests.UpdateSpecificationStatus.Update(specificationId, "Approved");
        }

        private async Task RefreshFunding(string specificationId)
        {
            await Tests.RefreshFunding.Update(specificationId);
        }

        private async Task ApproveFunding(string specificationId)
        {
            await Tests.ApproveFunding.Update(specificationId);
        }

        private async Task PublishFunding(string specificationId)
        {
            await Tests.PublishFunding.Update(specificationId);
        }

        private async Task ReleaseToChannels(string specificationId, IEnumerable<string> channels)
        {
            ReleaseProvidersToChannelRequest releaseChannels = UpdateModels.ReleaseToChannel(channels);
            await Tests.ReleaseToChannels.Update(specificationId, releaseChannels);
        }

        protected void TraceInformation(string message) => Trace.TraceInformation(FormatMessage(message));

        protected void TraceError(Exception error,
            string message) => Trace.TraceError(FormatMessage($"{message}\n{error}"));

        private string FormatMessage(string message) => $"[{NewUtcNowJsonString()}] {message}";

        protected string NewUtcNowJsonString() => DateTime.UtcNow.ToString("O");
    }
}