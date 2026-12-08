using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record SageMakerMachineLearningModelResourceData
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
    /// The ARN of the Amazon SageMaker training job that represents the source model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SageMakerJobArn")]
    public string? SageMakerJobArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
