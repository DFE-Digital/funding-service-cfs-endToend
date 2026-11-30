namespace CalculateFunding.EndToEnd.Tests.Jobs
{
    public static class JobTypes
    {
        public const string CreateSpecificationJob = nameof(CreateSpecificationJob);

        public const string CreateInstructAllocationJob = nameof(CreateInstructAllocationJob);

        public const string MapDatasetJob = nameof(MapDatasetJob);
        
        public const string PublishAllProviderFundingJob = nameof(PublishAllProviderFundingJob);
        
        public const string ApproveAllProviderFundingJob = nameof(ApproveAllProviderFundingJob);
        
        public const string RefreshFundingJob = nameof(RefreshFundingJob);

        public const string MapScopedDatasetJob = nameof(MapScopedDatasetJob);

        public const string ReleaseProvidersToChannelsJob = nameof(ReleaseProvidersToChannelsJob);
    }
}