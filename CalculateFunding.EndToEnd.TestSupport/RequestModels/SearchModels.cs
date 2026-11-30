using System.Collections.Generic;
using CalculateFunding.Common.Models.Search;

namespace CalculateFunding.EndToEnd.TestSupport.RequestModels
{
    public static class SearchModels
    {
        public static SearchModel Specifications(string searchTerm)
            => new SearchModel
            {
                SearchTerm = searchTerm,
                PageNumber = 1,
                Top = 50
            };

        public static SearchModel CalculationResults(string calculationId) =>
            new SearchModel
            {
                Top = 10,
                PageNumber = 1,
                IncludeFacets = false,
                SearchTerm = string.Empty,
                Filters = new Dictionary<string, string[]>
                {
                    {
                        "calculationId", new[]
                        {
                            calculationId
                        }
                    }
                }
            };
    }
}