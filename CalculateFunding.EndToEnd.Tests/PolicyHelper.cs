using Polly;
using System;
using System.Net.Http;

namespace CalculateFunding.EndToEnd.Tests
{
    public static class PolicyHelper
    {
        public static IAsyncPolicy HttpRequestExceptionPolicy =>
         Policy.Handle<HttpRequestException>()
                   .WaitAndRetryAsync(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5) });

    }
}
