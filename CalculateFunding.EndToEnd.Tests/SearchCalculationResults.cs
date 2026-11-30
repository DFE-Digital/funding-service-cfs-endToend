using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Results.Models;
using CalculateFunding.Common.Models.Search;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using CalculateFunding.EndToEnd.TestSupport.RequestModels;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class SearchCalculationResults
    {
        public static async Task Search(string calculationId)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.ResultsClient);
            
            //Arrange
            SearchModel searchRequest = SearchModels.CalculationResults(calculationId);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync("results/calculation-provider-results-search", searchRequest.AsJsonStringContent()));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the response to be a success (it was {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a search result");

            CalculationProviderResultSearchResults searchResults = responseMessage.Content
                .AsPoco<CalculationProviderResultSearchResults>();

            searchResults
                .TotalCount
                .Should()
                .NotBe(0, "we expected only one result back given we supplied the full name");
        }
    }
}
