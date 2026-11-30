using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Support;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RestSharp;
using RestSharp.Serializers.SystemTextJson;

namespace CalculateFunding.EndToEnd.Tests.Jobs
{
    public class BackEndProxy
    {
        private const string UndoEndPoint = "publishing/undo";
        private const string JobsStatusEndPoint = "jobs";
        private const string LatestJobsEndPoint = "jobs/latest";
        
        private const string ApiKeyHeader = "Ocp-Apim-Subscription-Key";

        private readonly string _jobsBaseUri;
        private readonly string _undoBaseUri;
        private readonly string _publishingApiKey;
        private readonly string _jobsApiKey;
        
        private static readonly JsonSerializerSettings JsonSerializerSettings;

        public BackEndProxy(string jobsBaseUri,
            string undoBaseUri,
            string publishingApiKey,
            string jobsApiKey)
        {
            Guard.IsNotEmptyOrWhiteSpace(publishingApiKey, nameof(publishingApiKey));
            Guard.IsNotEmptyOrWhiteSpace(jobsApiKey, nameof(jobsApiKey));
            Guard.IsNotEmptyOrWhiteSpace(jobsBaseUri, nameof(jobsBaseUri));
            Guard.IsNotEmptyOrWhiteSpace(undoBaseUri, nameof(undoBaseUri));

            _jobsBaseUri = jobsBaseUri;
            _undoBaseUri = undoBaseUri;
            _publishingApiKey = publishingApiKey;
            _jobsApiKey = jobsApiKey;
        }

        static BackEndProxy()
        {
            JsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
        }

        public async Task<string> CreateUndoJob(string forCorrelationId, bool isHardDelete)
        {
            Guard.IsNotEmptyOrWhiteSpace(forCorrelationId, nameof(forCorrelationId));

            Job job = await MakeRequest<Job>(new Uri(
                    new Uri(_undoBaseUri),
                    $"{UndoEndPoint}/{forCorrelationId}/{isHardDelete}"), 
                _publishingApiKey,
                Method.GET);

            Guard.IsNotNull(job, nameof(job), "Failed to create undo job");

            return job.JobId;
        }

        public async Task<Job> GetJob(string jobId)
        {
            Guard.IsNotEmptyOrWhiteSpace(jobId, nameof(jobId));

            Job job = await MakeRequest<Job>(new Uri(
                    new Uri(_jobsBaseUri),
                    $"{JobsStatusEndPoint}/{jobId}"), 
                _jobsApiKey,
                Method.GET);

            Guard.IsNotNull(job, nameof(job), $"Didn't locate job with id {jobId}");

            return job;
        }

        public async Task<IEnumerable<Job>> GetLatestJobs(string specificationId,
            string jobType)
        {
            Guard.IsNotEmptyOrWhiteSpace(specificationId, nameof(specificationId));
            Guard.IsNotEmptyOrWhiteSpace(jobType, nameof(jobType));

            IDictionary<string, Job> jobs = await MakeRequest<IDictionary<string, Job>>(new Uri(
                    new Uri(_jobsBaseUri),
                    $"{LatestJobsEndPoint}?specificationId={specificationId}&jobDefinitionIds={jobType}"),
                _jobsApiKey,
                Method.GET);

            return jobs?.Values ?? ArraySegment<Job>.Empty;
        }

        private async Task<TResult> MakeRequest<TResult>(Uri uri, string apiKey, Method method)
        {
            IRestClient client = new RestClient()
                .UseSystemTextJson(new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })
                .AddDefaultHeader(ApiKeyHeader, apiKey);

            return GetResult(await client.ExecuteGetAsync<TResult>(new RestRequest(uri, method)));
        }

        private TResult GetResult<TResult>(IRestResponse<TResult> response)
        {
            if (response.IsSuccessful)
            {
                return response.Data;
            }

            if (response.StatusCode.IsSuccess())
            {
                return JsonConvert.DeserializeObject<TResult>(response.Content, JsonSerializerSettings);
            }
            
            throw new Exception($"{response.Content}{Environment.NewLine}Response Status Code: {response.StatusDescription} [{(int)response.StatusCode}]");
        }
    }
}