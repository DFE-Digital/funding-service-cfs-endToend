using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class CreateAdditionalCalculation
    {
        public static async Task Create(string specificationId,
            CalculationCreateModel calculation)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.CalcsClient);
            
            //Act
            HttpResponseMessage responseMessage = await httpRequestClient
                .PostAsync($"calcs/specifications/{specificationId}/calculations", 
                    calculation.AsJsonStringContent());

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the calculation to be created (received status {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a newly created calculation version");

            Calculation newCalculation = responseMessage
                .Content
                .AsPoco<Calculation>();

            newCalculation
                .Id
                .Should()
                .NotBeNullOrWhiteSpace("we expected the new calculation id to contain a value");
        }
    }
}
