using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GroupVersion
{
    /// <summary>
    /// The ARN of the connector definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectorDefinitionVersionArn")]
    public string? ConnectorDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the core definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreDefinitionVersionArn")]
    public string? CoreDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the device definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceDefinitionVersionArn")]
    public string? DeviceDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the function definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionDefinitionVersionArn")]
    public string? FunctionDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the logger definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggerDefinitionVersionArn")]
    public string? LoggerDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the resource definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDefinitionVersionArn")]
    public string? ResourceDefinitionVersionArn { get; init; }

    /// <summary>
    /// The ARN of the subscription definition version for this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionDefinitionVersionArn")]
    public string? SubscriptionDefinitionVersionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
