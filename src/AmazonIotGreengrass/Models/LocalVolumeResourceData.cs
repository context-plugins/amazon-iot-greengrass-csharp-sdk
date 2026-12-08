using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record LocalVolumeResourceData
{
    /// <summary>
    /// The absolute local path of the resource inside the Lambda environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPath")]
    public string? DestinationPath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupOwnerSetting")]
    public GroupOwnerSetting? GroupOwnerSetting { get; init; }

    /// <summary>
    /// The local absolute path of the volume resource on the host. The source path for a volume resource type cannot start with ''/sys''.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePath")]
    public string? SourcePath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
