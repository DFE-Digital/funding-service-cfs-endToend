using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.Extensions;
using CalculateFunding.Common.Models.Versioning;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class UpdateSpecificationStatus
    {
        public static async Task Update(string specificationId,
            string status)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.SpecsClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PutAsync($"specs/specification-edit-status?specificationId={specificationId}",
                    new PublishStatusRequestModel
                    {
                        PublishStatus = status.AsEnum<PublishStatus>()
                    }.AsJsonStringContent()));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the specification:'{specificationId}' to be updated (received status {responseMessage?.StatusCode})");
        }
    }
}