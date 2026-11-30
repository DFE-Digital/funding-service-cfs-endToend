using System;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.Common.ApiClient.Specifications.Models;
using CalculateFunding.Common.Extensions;
using CalculateFunding.EndToEnd.TestSupport.Helpers;

namespace CalculateFunding.EndToEnd.TestSupport.RequestModels
{
    public static class CreateModels
    {
        public static CreateSpecificationModel Specification(string fundingStreamId,
            string fundingPeriodId,
            string providerVersionId) =>
            new CreateSpecificationModel
            {
                FundingPeriodId = fundingPeriodId,
                Name = RandomString.Create(),
                FundingStreamIds = new[] {fundingStreamId},
                Description = $"From end to end tests at {DateTime.Now}",
                ProviderVersionId = providerVersionId
            };

        public static CreateNewDatasetModel Dataset(string definitionId,
            string filename,
            string name,
            string description,
            string fundingStreamId) =>
            new CreateNewDatasetModel
            {
                DefinitionId = definitionId,
                Filename = filename,
                Name = name,
                Description = description,
                FundingStreamId = fundingStreamId
            };

        public static DatasetMetadataViewModelRaw DatasetMetadata(string dataDefinitionId,
            string datasetId,
            string name,
            string description,
            string authorId,
            string authorName,
            byte[] stream,
            string fundingStreamId) =>
            new DatasetMetadataViewModelRaw
            {
                DataDefinitionId = dataDefinitionId,
                DatasetId = datasetId,
                Name = name,
                Description = description,
                AuthorId = authorId,
                AuthorName = authorName,
                Stream = stream,
                FundingStreamId = fundingStreamId
            };

        public static PreviewRequest PreviewCalculation(
            string specificationId,
            string calculationName,
            string sourceCode = "return 10",
            string calculationId = "temp-calc-id",
            string providerId = null) =>
            new PreviewRequest
            {
                CalculationId = calculationId,
                SpecificationId = specificationId,
                SourceCode = sourceCode,
                Name = calculationName,
                ProviderId = providerId
            };

        public static CalculationCreateModel CreateCalculation(
            string specificationId,
            string calculationName,
            string sourceCode = "return 10",
            string valueType = "Number") =>
            new CalculationCreateModel
            {
                SpecificationId = specificationId,
                SourceCode = sourceCode,
                Name = calculationName,
                Description = $"From end to end tests at {DateTime.Now}",
                ValueType = valueType.AsEnum<CalculationValueType>()
            };

        public static CreateDefinitionSpecificationRelationshipModel CreateDefinitionSpecificationRelationship(
            string datasetPrefix,
            string specificationId,
            string datasetDefinitionId) =>
            new CreateDefinitionSpecificationRelationshipModel
            {
                DatasetDefinitionId = datasetDefinitionId,
                SpecificationId = specificationId,
                Name = $"{datasetPrefix} Dataset",
                Description = $"From end to end tests at {DateTime.Now}",
                IsSetAsProviderData = true
            };
    }
}