using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record GetBulkDeploymentStatusResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkDeploymentMetrics")]
    public BulkDeploymentMetrics? BulkDeploymentMetrics { get; init; }

    /// <summary>
    /// The status of the bulk deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkDeploymentStatus")]
    public BulkDeploymentStatus? BulkDeploymentStatus { get; init; }

    /// <summary>
    /// The time, in ISO format, when the deployment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// Error details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public IReadOnlyList<ErrorDetail>? ErrorDetails { get; init; }

    /// <summary>
    /// Error message
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Tag(s) attached to the resource arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBulkDeploymentStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BulkDeploymentMetrics.ValueEquals(other.BulkDeploymentMetrics)
            && BulkDeploymentStatus.ValueEquals(other.BulkDeploymentStatus)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BulkDeploymentMetrics);
        hash.AddValue(BulkDeploymentStatus);
        hash.AddValue(CreatedAt);
        hash.AddValue(ErrorDetails);
        hash.AddValue(ErrorMessage);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
