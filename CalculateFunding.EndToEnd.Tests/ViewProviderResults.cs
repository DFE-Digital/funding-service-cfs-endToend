using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ProviderResult = CalculateFunding.Common.ApiClient.Results.Models.ProviderResult;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using FluentAssertions;
using ReleasePublishedProviderTransaction = CalculateFunding.Common.ApiClient.Publishing.Models.ReleasePublishedProviderTransaction;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class ViewProviderResults
    {
        private const int DelayTime = 5000;

        public static async Task<IEnumerable<ProviderResult>> Get(string specificationId)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.ResultsClient);

            int counter = 0;

            IEnumerable<ProviderResult> providerResults = null;

            //Act
            while (true)
            {
                HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                    .GetAsync($"results/get-specification-provider-results?specificationId={specificationId}&top=10"));

                if (!responseMessage.IsSuccessStatusCode)
                {
                    break;
                }

                providerResults = responseMessage
                    .Content
                    .AsPoco<ProviderResult[]>();

                if (providerResults?.Any() == true || counter++ == 120)
                {
                    break;
                }

                int timeElapsed = counter * DelayTime / 1000;

                Debug.WriteLine($"Still waiting for results, time elapsed = {timeElapsed} seconds");

                await Task.Delay(DelayTime);
            }

            //Assert
            providerResults
                .Should()
                .NotBeNullOrEmpty("we expect there to be provider results returned within 10 mins.");

            return providerResults;
        }

        public static async Task<IEnumerable<ReleasePublishedProviderTransaction>> GetPublishedTransactions(string specificationId, string providerId,
            int releasedVersionsCount = 1, string[] releasedVersionChannels = null)
        {
            releasedVersionChannels ??= new string[] { "Payment" };

            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PublishingClient);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .GetAsync($"specifications/{specificationId}/provider/{providerId}/publishedprovidertransactions"));

            responseMessage.IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the response to be a success (it was {responseMessage?.StatusCode})");

            IEnumerable<ReleasePublishedProviderTransaction> providerTransactions = responseMessage.Content.AsPoco<ReleasePublishedProviderTransaction[]>();

            IEnumerable<ReleasePublishedProviderTransaction> releasedProviderTransactions = providerTransactions
                                                            ?.Where(_ => _.Status == Common.ApiClient.Publishing.Models.PublishedProviderStatus.Released)
                                                            ?.OrderBy(_ => _.Date);

            releasedProviderTransactions
                .Count()
                .Should()
                .Be(releasedVersionsCount, $"we expected the number of released versions to be {releasedVersionsCount}");

            releasedProviderTransactions
                .Select(_ => _.ChannelCode)
                .Should()
                .BeEquivalentTo(releasedVersionChannels, $"we expected the released to channels to be {string.Join(",", releasedVersionChannels)}");

            return providerTransactions;
        }
    }
}