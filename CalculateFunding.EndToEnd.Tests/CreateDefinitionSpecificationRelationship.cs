using System.Net.Http;
using System.Threading.Tasks;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport;
using CalculateFunding.EndToEnd.TestSupport.Config;
using CalculateFunding.EndToEnd.TestSupport.Helpers;
using FluentAssertions;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class CreateDefinitionSpecificationRelationship
    {
        public static async Task<DefinitionSpecificationRelationship> Create(CreateDefinitionSpecificationRelationshipModel relationshipRequest)
        {
            //Arrange
            using HttpRequestClient httpRequestClient = new HttpRequestClient(Constants.ApiClients.DatasetsClient);
            
            //Act
            HttpResponseMessage responseMessage = await PolicyHelper.HttpRequestExceptionPolicy.ExecuteAsync(() => httpRequestClient
                .PostAsync("datasets/create-definitionspecification-relationship",
                    relationshipRequest.AsJsonStringContent()));

            //Assert
            responseMessage
                .IsSuccessStatusCode
                .Should()
                .BeTrue($"we expected the dataset relationship to be created (received status {responseMessage?.StatusCode})");

            responseMessage
                .Content
                .Should()
                .NotBeNull("we expected the response to contain a newly created relationship model");

            DefinitionSpecificationRelationship definitionSpecificationRelationship = responseMessage
                .Content
                .AsPoco<DefinitionSpecificationRelationship>();

            return definitionSpecificationRelationship;
        }
    }
}
