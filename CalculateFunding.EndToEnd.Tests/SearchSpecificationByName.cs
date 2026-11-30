using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using CalculateFunding.EndToEnd.TestSupport.RequestModels;
using FluentAssertions;
using Newtonsoft.Json.Linq;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class SearchSpecificationByName
    {
        public static async Task Search(string specificationName, string expectedStatus = "Draft")
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.SpecsClient);
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync("specs/specifications-search", HttpContentGenerator.CreateStringContent(SearchModels.Specifications(specificationName))));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the response to be a success (it was {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a search result");

            IDictionary<string, object> results = JObject.Parse(await responseMessage.Content.ReadAsStringAsync()).ToDictionary();
            IDictionary<string, object> resultsItem = JArray.FromObject(results["results"]).ToDictionary();

            results["totalCount"].Should().Be(1, "we expected only one result back given we supplied the full name");
            resultsItem["id"].ToString().Should().NotBeNullOrWhiteSpace("we would expect an id to be returned");
            resultsItem["name"].ToString().Should().Be(specificationName, "we would expected the name to be the same as what is searched");
            resultsItem["status"].ToString().Should().Be(expectedStatus, "we would expect the status to be updated correctly");
        }
    }
}
