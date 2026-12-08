using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record Component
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentName")]
    public string? ComponentName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestVersion")]
    public ComponentLatestVersion? LatestVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
