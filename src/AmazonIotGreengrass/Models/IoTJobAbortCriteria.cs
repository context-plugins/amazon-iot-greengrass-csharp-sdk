using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record IoTJobAbortCriteria
{
    /// <summary>
    /// The type of job deployment failure that can cancel a job.
    /// </summary>
    [JsonPropertyName("failureType")]
    public required FailureType FailureType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The action to perform when the criteria are met.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("action")]
    public string Action { get; private init; } = "CANCEL";

    /// <summary>
    /// The minimum percentage of failureType failures that occur before the job can cancel. This parameter supports up to two digits after the decimal (for example, you can specify 10.9 or 10.99, but not 10.999).
    /// </summary>
    [JsonPropertyName("thresholdPercentage")]
    public required double ThresholdPercentage { get; init; }

    /// <summary>
    /// The minimum number of things that receive the configuration before the job can cancel.
    /// </summary>
    [JsonPropertyName("minNumberOfExecutedThings")]
    public required int MinNumberOfExecutedThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
