using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Extensions;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using CalculateFunding.EndToEnd.TestSupport.RequestModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class Setup
    {
        public static async Task SetupProviderVersion(string providerVersionId,
            string providerVersionFilename)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.ProvidersClient);

            //TODO; we need to setup the current provider version for the funding stream here

            HttpResponseMessage responseMessage = await httpRequestClient
                .GetHeadAsync($"providers/versions/{providerVersionId}");

            if (responseMessage.StatusCode == HttpStatusCode.NotFound)
            {
                responseMessage = await httpRequestClient
                    .PostAsync($"providers/versions/{providerVersionId}", GetResourceContent(providerVersionFilename).AsJsonStringContent());

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to create provider version.");
                }
            }
        }

        public static async Task SetupDatasetDefinition(string datasetDefinitionId,
            string datasetDefinitionFilename)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.DatasetsClient);

            HttpResponseMessage responseMessage = await httpRequestClient
                .GetAsync($"datasets/get-dataset-definition-by-id?datasetDefinitionId={datasetDefinitionId}");

            if (responseMessage.StatusCode == HttpStatusCode.NotFound)
            {
                responseMessage = await httpRequestClient
                    .PostAsync("datasets/data-definitions", GetResourceContent(datasetDefinitionFilename).AsJsonStringContent());

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to create dataset definition.");
                }
            }
        }

        public static async Task<(string, string)> SetupDataset(string datasetDefintionId,
            string filename,
            string name,
            string description,
            string fundingStreamId)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.DatasetsClient);

            HttpResponseMessage responseMessage = await httpRequestClient
                .PostAsync("datasets/create-new-dataset",
                    HttpContentGenerator.CreateStringContent(
                        CreateModels.Dataset(datasetDefintionId,
                            filename,
                            name,
                            description,
                            fundingStreamId)));

            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new Exception("Failed to create dataset.");
            }

            string responseContent = await responseMessage.Content.ReadAsStringAsync();

            IDictionary<string, object> newDataset = JObject.Parse(responseContent).ToDictionary();

            responseMessage = await httpRequestClient
                .PostAsync($"datasets/upload-raw-dataset-file/{filename}",
                    HttpContentGenerator.CreateStringContent(CreateModels.DatasetMetadata(datasetDefintionId,
                        newDataset["datasetId"].ToString(),
                        name,
                        description,
                        "EndToEnd",
                        "EndToEnd",
                        GetResourceByteArray(filename),
                        fundingStreamId)));

            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new Exception("Failed to upload dataset.");
            }

            responseMessage = await httpRequestClient
                .PostAsync("datasets/validate-dataset", responseContent.AsJsonStringContent());

            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new Exception("Failed to validate dataset.");
            }

            DatasetValidationStatusModel datasetValidationStatusModel = responseMessage.Content.AsPoco<DatasetValidationStatusModel>();

            return (datasetValidationStatusModel.DatasetId, datasetValidationStatusModel.OperationId);
        }

        private static string GetResourceContent(string fileName)
        {
            string resourceName = $"CalculateFunding.EndToEnd.Tests.Resources.{fileName}";

            string result = typeof(FullEndToEnd)
                .Assembly
                .GetEmbeddedResourceFileContents(resourceName);

            if (string.IsNullOrWhiteSpace(result))
            {
                throw new InvalidOperationException($"Unable to find resource for filename '{fileName}'");
            }

            return result;
        }

        private static byte[] GetResourceByteArray(string fileName)
        {
            string resourceName = $"CalculateFunding.EndToEnd.Tests.Resources.{fileName}";

            byte[] result = typeof(FullEndToEnd)
                .Assembly
                .GetEmbeddedResourceFileContentsByteArray(resourceName);

            if (result.Length == 0)
            {
                throw new InvalidOperationException($"Unable to find resource for filename '{fileName}'");
            }

            return result;
        }

        public static async Task SetupFundingConfig(string fundingPeriodId,
            string type,
            string period,
            string fundingStreamId)
        {
            object fundingPeriod = new
            {
                fundingPeriods = new[]
                {
                    new
                    {
                        startDate = "2019-09-01T00:00:00+01:00",
                        endDate = "2020-08-31T00:00:00+01:00",
                        period,
                        type,
                        id = fundingPeriodId,
                        name = $"{fundingPeriodId} test period"
                    }
                }
            };

            using (HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PoliciesClient))
            {
                HttpResponseMessage responseMessage = await httpRequestClient
                    .PostAsync("fundingperiods", fundingPeriod.AsJsonStringContent());

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to add new funding period. Status code = {responseMessage.StatusCode}");
                }
            }

            using (HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PoliciesClient))
            {
                dynamic fundingTemplate = JObject.Parse(GetResourceContent($"FundingTemplate-{fundingStreamId}-1.0.json"));
                
                if (fundingTemplate.schemaVersion == "1.0")
                {
                    fundingTemplate.funding.fundingPeriod.id = fundingPeriodId;
                }

                HttpResponseMessage responseMessage = await httpRequestClient
                    .PostAsync($"templates/{fundingStreamId}/{fundingPeriodId}/1.0", ((object)fundingTemplate).AsJsonStringContent());

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to add new funding Template. Status code = {responseMessage.StatusCode}");
                }
            }

            using (HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PoliciesClient))
            {
                object orgGroupings = GetOrgGroupings();

                HttpResponseMessage responseMessage = await httpRequestClient
                    .PostAsync($"configuration/{fundingStreamId}/{fundingPeriodId}",
                        orgGroupings.AsJsonStringContent());

                if (!responseMessage.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to add new funding config. Status code = {responseMessage?.StatusCode}");
                }
            }
        }

        public static async Task SetupProfilingPattern(string fundingPeriodId,
            string fundingPeriodType,
            string fundingStreamId,
            string fundingLineCode)
        {
            dynamic profilingPattern = JObject.Parse(GetResourceContent($"{fundingPeriodType}-{fundingStreamId}-{fundingLineCode}.json"));

            profilingPattern.pattern.fundingPeriodId = fundingPeriodId;
            profilingPattern.pattern.fundingLineCode = fundingLineCode;

            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.ProfilingClient);
            
            HttpResponseMessage responseMessage = await httpRequestClient
                .PostAsync("profiling/patterns", HttpContentGenerator.CreateStringContent(profilingPattern));

            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to add new profiling period. Status code = {responseMessage?.StatusCode}");
            }
        }

        private static object GetOrgGroupings()
        {
            string sb = GetResourceContent("defaultOrganisationGroupings.json");
            return JsonConvert.DeserializeObject<FundingConfigurationViewModel>(sb.ToString());
        }

        public class FundingConfigurationViewModel
        {
            [JsonProperty("defaultTemplateVersion")]
            public string DefaultTemplateVersion { get; set; }

            [JsonProperty("organisationGroupings")]
            public IEnumerable<OrganisationGroupingConfiguration> OrganisationGroupings { get; set; }

            [JsonProperty("releaseChannels")]
            public IEnumerable<FundingConfigurationChannel> ReleaseChannels { get; set; }

            [JsonProperty("releaseActionGroups")]
            public IEnumerable<ReleaseActionGroup> ReleaseActionGroups { get; set; }

            [JsonProperty("approvalMode")] public ApprovalMode ApprovalMode { get; set; }

            [JsonProperty("paymentOrganisationSource")]
            public PaymentOrganisationSource PaymentOrganisationSource { get; set; }
        }

        [JsonConverter(typeof(StringEnumConverter))]
        public enum PaymentOrganisationSource
        {
            Undefined = 0,
            PaymentOrganisationAsProvider = 1,
            PaymentOrganisationFields = 2
        }

        [JsonConverter(typeof(StringEnumConverter))]
        public enum ApprovalMode
        {
            Undefined = 0,

            All = 1,

            Batches = 2
        }

        public class ProviderTypeMatch
        {
            [JsonProperty("providerType")] public string ProviderType { get; set; }

            [JsonProperty("providerSubtype")] public string ProviderSubtype { get; set; }
        }

        public class OrganisationGroupingConfiguration
        {
            [JsonProperty("groupTypeIdentifier")] public string GroupTypeIdentifier { get; set; }

            [JsonProperty("groupingReason")] public string GroupingReason { get; set; }

            [JsonProperty("groupTypeClassification")]
            public string GroupTypeClassification { get; set; }

            [JsonProperty("organisationGroupTypeCode")]
            public string OrganisationGroupTypeCode { get; set; }

            [JsonProperty("providerTypeMatch")] public IEnumerable<ProviderTypeMatch> ProviderTypeMatch { get; set; }
        }

        public class FundingConfigurationChannel
        {
            [JsonProperty("organisationGroupings")]
            public IEnumerable<OrganisationGroupingConfiguration> OrganisationGroupings { get; set; }

            [JsonProperty("channelCode")]
            public string ChannelCode { get; set; }

            [JsonProperty("providerTypeMatch")]
            public IEnumerable<ProviderTypeMatch> ProviderTypeMatch { get; set; }

            [JsonProperty("providerStatus")]
            public IEnumerable<string> ProviderStatus { get; set; }

            [JsonProperty("isVisible")]
            public bool IsVisible { get; set; }
        }

        public class ReleaseActionGroup
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("sortOrder")]
            public int SortOrder { get; set; }

            [JsonProperty("description")]
            public string Description { get; set; }

            [JsonProperty("channelCodes")]
            public IEnumerable<string> ChannelCodes { get; set; }
        }
    }
}