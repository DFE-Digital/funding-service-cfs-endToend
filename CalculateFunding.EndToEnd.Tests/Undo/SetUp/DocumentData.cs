namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class DocumentData
    {
        public ProviderIdentity Provider { get; set; }

        public DocumentVersion Version { get; set; }
        
        public PublishedProviderStatus Status { get; set; }
    }
}