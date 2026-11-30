using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;
using System.Linq;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class PreviewCalculation
    {
        public static async Task Preview(PreviewRequest previewRequest,
            bool expectSuccess = true,
            object expectedValue = null)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.CalcsClient);

            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync("calcs/compile-preview", HttpContentGenerator.CreateStringContent(previewRequest)));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"Api response was {responseMessage.StatusCode} - {responseMessage.ReasonPhrase}");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a compile preview response object");

            PreviewResponse previewResponse = responseMessage.Content
                .AsPoco<PreviewResponse>();

            if (expectSuccess)
            {
                previewResponse
                    .CompilerOutput
                    .Success
                    .Should()
                    .BeTrue("we expected the code to compile successfully");

                previewResponse
                    .CompilerOutput
                    .CompilerMessages
                    .Should()
                    .BeNullOrEmpty($"we expected the compiler messages to be empty (CompilerMessages:{string.Join(",", previewResponse.CompilerOutput.CompilerMessages)})");

                if (expectedValue != null)
                {
                    previewResponse
                        .PreviewProviderCalculation
                        .CalculationResult
                        .Value
                        .Should()
                        .Be(expectedValue);
                }
            }
            else
            {
                previewResponse
                    .CompilerOutput
                    .Success
                    .Should()
                    .BeFalse("we expected the code to not compile successfully");

                previewResponse
                    .CompilerOutput
                    .CompilerMessages
                    .Should()
                    .NotBeNullOrEmpty("we expected the compiler messages to contain a messages");
            }
        }
    }
}