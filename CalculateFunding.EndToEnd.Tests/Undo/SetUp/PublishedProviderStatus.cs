using System.Text.Json.Serialization;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PublishedProviderStatus
    {
        Approved,
        Draft,
        Released,
        Updated   
    }
}