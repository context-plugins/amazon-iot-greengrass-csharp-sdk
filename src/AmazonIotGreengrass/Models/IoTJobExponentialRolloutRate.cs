using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record IoTJobExponentialRolloutRate
{
    /// <summary>
    /// The minimum number of devices that receive a pending job notification, per minute, when the job starts. This parameter defines the initial rollout rate of the job.
    /// </summary>
    [JsonPropertyName("baseRatePerMinute")]
    public required int BaseRatePerMinute { get; init; }

    /// <summary>
    /// The exponential factor to increase the rollout rate for the job. This parameter supports up to one digit after the decimal (for example, you can specify 1.5, but not 1.55).
    /// </summary>
    [JsonPropertyName("incrementFactor")]
    public required double IncrementFactor { get; init; }

    [JsonPropertyName("rateIncreaseCriteria")]
    public required IoTJobRateIncreaseCriteria RateIncreaseCriteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
