using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.Tests.Jobs;
using CalculateFunding.EndToEnd.Tests.Support;
using CalculateFunding.EndToEnd.TestSupport.Enums;

namespace CalculateFunding.EndToEnd.Tests
{
    public class JobMonitor
    {
        private readonly BackEndProxy _backEndProxy;
        private const int RetryDelayMilliseconds = 10000;

        public JobMonitor(BackEndProxy backEndProxy)
        {
            _backEndProxy = backEndProxy;
        }

        public async Task WaitUntilJobSucceeds(string specificationId,
            string jobType,
            int timeOutSeconds = 90,
            int requiredConditionChecks = 1,
            int recheckConditionsDelayMilliseconds = 2000)
        {
            Guard.IsNotEmptyOrWhiteSpace(specificationId, nameof(specificationId));
            Guard.IsNotEmptyOrWhiteSpace(jobType, nameof(jobType));

            await Wait.Until(() => TheJobsSucceed(specificationId, jobType),
                $"Failed to complete {jobType}",
                timeOutSeconds,
                RetryDelayMilliseconds,
                requiredConditionChecks,
                recheckConditionsDelayMilliseconds);
        }

        private async Task<bool> TheJobsSucceed(string specificationId,
            string jobTypes)
        {
            IEnumerable<Job> jobs = (await _backEndProxy.GetLatestJobs(specificationId, jobTypes))?.ToArray() ?? ArraySegment<Job>.Empty;

            return jobs.Any() &&
                   jobs.All(_ => _ is
                   {
                       RunningStatus: RunningStatus.Completed,
                       CompletionStatus: CompletionStatus.Succeeded
                   });
        }
    }
}