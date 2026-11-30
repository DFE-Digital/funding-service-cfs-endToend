using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Publishing.Models;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{

    public static class ReleaseToChannels
    {
        public static async Task Update(string specificationId, ReleaseProvidersToChannelRequest channels)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.PublishingClient);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync($"specifications/{specificationId}/release",
                    HttpContentGenerator.CreateStringContent(channels)));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the specification:'{specificationId}' to start a publish (received status {responseMessage?.StatusCode})");
        }
    }
}
