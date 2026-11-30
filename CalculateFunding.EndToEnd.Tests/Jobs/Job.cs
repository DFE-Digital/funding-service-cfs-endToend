using System.Collections.Generic;
using CalculateFunding.EndToEnd.TestSupport.Enums;

namespace CalculateFunding.EndToEnd.Tests.Jobs
{
    public class Job
    {
        public string JobId { get; set; }   
            
        public RunningStatus RunningStatus { get; set; }
        
        public CompletionStatus? CompletionStatus { get; set; }
    }

    public class JobQueryResponse
    {
        public IEnumerable<Job> Results { get; set; }
    }
}