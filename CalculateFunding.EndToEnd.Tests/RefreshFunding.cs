using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class RefreshFunding
    {
        public static async Task Update(string specificationId)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PublishingClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync($"specifications/{specificationId}/refresh", null));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the specification:'{specificationId}' to start a refresh (received status {responseMessage?.StatusCode})");
        }
    }
}
