using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class AssignDataSource
    {
        public static async Task Assign(AssignDatasourceModel assignRequestModel)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.DatasetsClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync("datasets/assign-datasource-to-relationship",
                    HttpContentGenerator.CreateStringContent(assignRequestModel)));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the datasource version to be assigned (received status {responseMessage?.StatusCode})");
        }
    }
}
