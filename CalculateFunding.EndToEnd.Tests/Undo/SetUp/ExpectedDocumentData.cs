using System.Collections.Generic;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class ExpectedDocumentData
    {
        public IEnumerable<VerificationDocumentData> PublishedFunding { get; set; }
        
        public IEnumerable<VerificationDocumentData> PublishedFundingVersions { get; set; }

        public IEnumerable<VerificationDocumentData> PublishedProviders { get; set; }
        
        public IEnumerable<VerificationDocumentData> PublishedProviderVersions { get; set; }    
    }
}