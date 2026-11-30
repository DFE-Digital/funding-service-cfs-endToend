using System;
using System.Threading.Tasks;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class Wait
    {
        public static async Task Until(Func<bool> condition,
            string timeOutMessage,
            int timeoutSeconds = 60,
            int retryDelayMilliseconds = 100)
        {
            int timeoutMilliseconds = timeoutSeconds * 1000;
            int startTime = Environment.TickCount;

            while (!condition())
            {
                if (Environment.TickCount - startTime >= timeoutMilliseconds)
                    throw new TimeoutException(timeOutMessage);

                await Task.Delay(retryDelayMilliseconds);
            }
        }

        public static async Task Until(Func<Task<bool>> condition,
                    string timeOutMessage,
                    int timeoutSeconds = 60,
                    int retryDelayMilliseconds = 100,
                    int requiredConditionChecks = 1,
                    int recheckConditionsDelayMilliseconds = 2000)
        {
            int timeoutMilliseconds = timeoutSeconds * 1000;
            int startTime = Environment.TickCount;
            int conditionCount = 0;

            while (conditionCount < requiredConditionChecks)
            {
                while (!await condition())
                {
                    if (Environment.TickCount - startTime >= timeoutMilliseconds)
                        throw new TimeoutException(timeOutMessage);

                    await Task.Delay(retryDelayMilliseconds);
                }
                if (++conditionCount < requiredConditionChecks)
                {
                    await Task.Delay(recheckConditionsDelayMilliseconds);
                }
            }
        }
    }
}