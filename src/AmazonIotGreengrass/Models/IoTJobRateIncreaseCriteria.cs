using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record IoTJobRateIncreaseCriteria
{
    /// <summary>
    /// The number of devices to receive the job notification before the rollout rate increases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfNotifiedThings")]
    public int? NumberOfNotifiedThings { get; init; }

    /// <summary>
    /// The number of devices to successfully run the configuration job before the rollout rate increases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSucceededThings")]
    public int? NumberOfSucceededThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
