using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{

    public static class PublishFunding
    {
        public static async Task Update(string specificationId)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PublishingClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync($"specifications/{specificationId}/publish", null));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the specification:'{specificationId}' to start a publish (received status {responseMessage?.StatusCode})");
        }
    }
}
