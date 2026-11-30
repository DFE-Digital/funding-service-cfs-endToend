using System.Collections.Generic;
using System.Text;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class CorrelationIdData
    {
        public string CorrelationId { get; set; }

        public IEnumerable<DocumentData> PublishedFunding { get; set; }
        
        public IEnumerable<DocumentData> PublishedFundingVersions { get; set; }

        public IEnumerable<DocumentData> PublishedProviders { get; set; }
        
        public IEnumerable<DocumentData> PublishedProviderVersions { get; set; }
    }
}