using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record CreateSoftwareUpdateJobResponse
{
    /// <summary>
    /// The IoT Job ARN corresponding to this update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IotJobArn")]
    public string? IotJobArn { get; init; }

    /// <summary>
    /// The IoT Job Id corresponding to this update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IotJobId")]
    public string? IotJobId { get; init; }

    /// <summary>
    /// The software version installed on the device or devices after the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformSoftwareVersion")]
    public string? PlatformSoftwareVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
