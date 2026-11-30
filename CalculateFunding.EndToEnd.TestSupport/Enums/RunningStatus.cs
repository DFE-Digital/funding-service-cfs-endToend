using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CalculateFunding.EndToEnd.TestSupport.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
    public enum RunningStatus
    {
        Queued, // Created and waiting to be actioned
        QueuedWithService, // Sent to the microservice to action
        InProgress, // Job is running
        Completed, // Job has completed
        Completing // Job is completing pre-completion jobs before being completed
    }
}
