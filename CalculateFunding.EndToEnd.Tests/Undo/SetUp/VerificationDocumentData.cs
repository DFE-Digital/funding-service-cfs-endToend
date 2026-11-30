namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class VerificationDocumentData : DocumentData
    {
        public bool SoftDeleted { get; set; }
        
        public bool HardDeleted { get; set; }
        
        public DocumentVersion Current { get; set; }
        
        public DocumentVersion Released { get; set; }
    }
}