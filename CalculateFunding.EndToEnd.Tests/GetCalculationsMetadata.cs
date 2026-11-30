using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class GetCalculationsMetadata
    {
        public static async Task<IEnumerable<CalculationMetadata>> Get(string specificationId,
            bool onlyTemplateCalculations = false)
        {
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.CalcsClient);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .GetAsync($"calcs/specifications/{specificationId}/calculations/metadata"));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the response to be a success (it was {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a search result");

            IEnumerable<CalculationMetadata> calculations = responseMessage.Content.AsPoco<IEnumerable<CalculationMetadata>>();

            calculations
                .Should()
                .NotBeNullOrEmpty("we expect to receive calculations metadata for the given specification");

            calculations
                .Any(_ => _.CalculationType == CalculationType.Template)
                .Should()
                .BeTrue("we expect at least one template calculation to be returned");

            return calculations.Where(_ => !onlyTemplateCalculations || _.CalculationType == CalculationType.Template);
        }
    }
}