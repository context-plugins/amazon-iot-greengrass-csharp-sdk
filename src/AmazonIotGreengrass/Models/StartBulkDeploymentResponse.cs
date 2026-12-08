using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record StartBulkDeploymentResponse
{
    /// <summary>
    /// The ARN of the bulk deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkDeploymentArn")]
    public string? BulkDeploymentArn { get; init; }

    /// <summary>
    /// The ID of the bulk deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkDeploymentId")]
    public string? BulkDeploymentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
