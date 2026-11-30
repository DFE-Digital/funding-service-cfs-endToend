using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;
using Newtonsoft.Json.Linq;
using Polly;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class EditTemplateCalculation
    {
        public static async Task Edit(string specificationId, string calculationId, object calculation, int expectedVersion = 2, bool skipInstruct = false)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.CalcsClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PutAsync($"calcs/specifications/{specificationId}/calculations/{calculationId}/{skipInstruct}",
                    HttpContentGenerator.CreateStringContent(calculation)));
                
            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the calculation to be updated (received status {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a new calculation version");

            IDictionary<string, object> updatedCalculation = JObject.Parse(await responseMessage.Content.ReadAsStringAsync()).ToDictionary();

            updatedCalculation["version"].Should().Be(expectedVersion, $"we expected the version to be incremented to version {expectedVersion}");
        }
    }
}
