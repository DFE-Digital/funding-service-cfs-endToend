using System;
using System.Collections.Generic;
using CalculateFunding.Common.ApiClient.Calcs.Models;
using CalculateFunding.Common.ApiClient.DataSets.Models;
using CalculateFunding.Common.ApiClient.Publishing.Models;
using CalculateFunding.Common.Extensions;

namespace CalculateFunding.EndToEnd.TestSupport.RequestModels
{
    public static class UpdateModels
    {
        public static CalculationEditModel EditCalculation(
            string specificationId,
            string calculationId,
            string calculationName,
            string sourceCode,
            string valueType = "Number") =>
            new CalculationEditModel
            {
                CalculationId = calculationId,
                SpecificationId = specificationId,
                SourceCode = sourceCode,
                Name = calculationName,
                Description = $"From end to end tests at {DateTime.Now}",
                ValueType = valueType.AsEnum<CalculationValueType>()
            };

        public static AssignDatasourceModel AssignDatasource(
            string relationshipId,
            string datasetId,
            int version) =>
            new AssignDatasourceModel
            {
                RelationshipId = relationshipId,
                DatasetId = datasetId,
                Version = version
            };

        public static ReleaseProvidersToChannelRequest ReleaseToChannel(
            IEnumerable<string> channels) =>
            new ReleaseProvidersToChannelRequest
            {
                Channels = channels
            };
    }
}