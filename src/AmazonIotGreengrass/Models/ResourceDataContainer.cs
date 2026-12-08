using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ResourceDataContainer
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalDeviceResourceData")]
    public LocalDeviceResourceData? LocalDeviceResourceData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalVolumeResourceData")]
    public LocalVolumeResourceData? LocalVolumeResourceData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3MachineLearningModelResourceData")]
    public S3MachineLearningModelResourceData? S3MachineLearningModelResourceData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SageMakerMachineLearningModelResourceData")]
    public SageMakerMachineLearningModelResourceData? SageMakerMachineLearningModelResourceData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerSecretResourceData")]
    public SecretsManagerSecretResourceData? SecretsManagerSecretResourceData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
