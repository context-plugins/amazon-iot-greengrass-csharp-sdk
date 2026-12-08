using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record BulkDeploymentResult
{
    /// <summary>
    /// The time, in ISO format, when the deployment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The ARN of the group deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentArn")]
    public string? DeploymentArn { get; init; }

    /// <summary>
    /// The ID of the group deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The current status of the group deployment: ''InProgress'', ''Building'', ''Success'', or ''Failure''.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStatus")]
    public string? DeploymentStatus { get; init; }

    /// <summary>
    /// The type of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentType")]
    public DeploymentType? DeploymentType { get; init; }

    /// <summary>
    /// Details about the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public IReadOnlyList<ErrorDetail>? ErrorDetails { get; init; }

    /// <summary>
    /// The error message for a failed deployment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// The ARN of the Greengrass group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupArn")]
    public string? GroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BulkDeploymentResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedAt.ValueEquals(other.CreatedAt)
            && DeploymentArn.ValueEquals(other.DeploymentArn)
            && DeploymentId.ValueEquals(other.DeploymentId)
            && DeploymentStatus.ValueEquals(other.DeploymentStatus)
            && DeploymentType.ValueEquals(other.DeploymentType)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && GroupArn.ValueEquals(other.GroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedAt);
        hash.AddValue(DeploymentArn);
        hash.AddValue(DeploymentId);
        hash.AddValue(DeploymentStatus);
        hash.AddValue(DeploymentType);
        hash.AddValue(ErrorDetails);
        hash.AddValue(ErrorMessage);
        hash.AddValue(GroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
