using System.Collections.Generic;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class UndoTestRun
    {
        public bool IsHardDelete { get; set; }
        
        public string ForCorrelationId { get; set; }
        
        public string SpecificationId { get; set; }

        public string PeriodName { get; set; }

        public IEnumerable<CorrelationIdData> CorrelationIds { get; set; }  
        
        public ExpectedDocumentData ExpectedDocuments { get; set; }
    }
}