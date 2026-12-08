using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record S3MachineLearningModelResourceData
{
    /// <summary>
    /// The absolute local path of the resource inside the Lambda environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPath")]
    public string? DestinationPath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerSetting")]
    public ResourceDownloadOwnerSetting? OwnerSetting { get; init; }

    /// <summary>
    /// The URI of the source model in an S3 bucket. The model package must be in tar.gz or .zip format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Uri")]
    public string? S3Uri { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
