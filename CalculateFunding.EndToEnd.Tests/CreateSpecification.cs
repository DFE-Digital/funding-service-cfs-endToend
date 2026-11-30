using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Specifications.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using CalculateFunding.EndToEnd.TestSupport.RequestModels;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests
{
    [TestClass]
    public static class CreateSpecification
    {
        public static async Task<SpecificationSummary> Create(string fundingStreamId, string fundingPeriodId, string providerVersionId)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.SpecsClient);
            
            //Act
            HttpResponseMessage responseMessage = await httpRequestClient
                .PostAsync("specs/specifications", 
                    CreateModels.Specification(fundingStreamId, fundingPeriodId, providerVersionId).AsJsonStringContent());

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the specification to be created (received status {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a newly created specification version");

            SpecificationSummary specificationSummary = responseMessage
                .Content
                .AsPoco<SpecificationSummary>();
                   
            return specificationSummary;
        }
    }
}
