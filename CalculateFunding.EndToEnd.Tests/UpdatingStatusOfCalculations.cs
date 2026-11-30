using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Models;
using CalculateFunding.Common.Extensions;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class UpdatingStatusOfCalculations
    {
        public static async Task Update(string calculationId,
            string status)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.CalcsClient);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PutAsync($"calcs/calculation-edit-status?calculationId={calculationId}",
                    new PublishStatusEditModel
                    {
                        PublishStatus = status.AsEnum<PublishStatus>()
                    }.AsJsonStringContent()));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the calculation:'{calculationId}' to be updated (received status {responseMessage?.StatusCode})");
        }
    }
}