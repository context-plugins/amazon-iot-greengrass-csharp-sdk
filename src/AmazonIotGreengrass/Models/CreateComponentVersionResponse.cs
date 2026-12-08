using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record CreateComponentVersionResponse
{
    /// <summary>
    /// The ARN of the component version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonPropertyName("componentName")]
    public required string ComponentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the component.
    /// </summary>
    [JsonPropertyName("componentVersion")]
    public required string ComponentVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the component was created, expressed in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("creationTimestamp")]
    public required DateTimeOffset CreationTimestamp { get; init; }

    [JsonPropertyName("status")]
    public required CloudComponentStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
