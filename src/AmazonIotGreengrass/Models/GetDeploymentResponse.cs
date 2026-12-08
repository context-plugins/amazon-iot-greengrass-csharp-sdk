using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record GetDeploymentResponse
{
    /// <summary>
    /// The ARN of the target IoT thing or thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The revision number of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionId")]
    public string? RevisionId { get; init; }

    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The name of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentName")]
    public string? DeploymentName { get; init; }

    /// <summary>
    /// The status of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStatus")]
    public DeploymentStatus? DeploymentStatus { get; init; }

    /// <summary>
    /// The ID of the IoT job that applies the deployment to target devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iotJobId")]
    public string? IotJobId { get; init; }

    /// <summary>
    /// The ARN of the IoT job that applies the deployment to target devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iotJobArn")]
    public string? IotJobArn { get; init; }

    /// <summary>
    /// The components to deploy. This is a dictionary, where each key is the name of a component, and each key's value is the version and configuration to deploy for that component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("components")]
    public IReadOnlyDictionary<string, ComponentDeploymentSpecification>? Components
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentPolicies")]
    public DeploymentPolicies? DeploymentPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iotJobConfiguration")]
    public DeploymentIoTJobConfiguration? IotJobConfiguration { get; init; }

    /// <summary>
    /// The time at which the deployment was created, expressed in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTimestamp")]
    public DateTimeOffset? CreationTimestamp { get; init; }

    /// <summary>
    /// Whether or not the deployment is the latest revision for its target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isLatestForTarget")]
    public bool? IsLatestForTarget { get; init; }

    /// <summary>
    /// The parent deployment's target ARN within a subdeployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentTargetArn")]
    public string? ParentTargetArn { get; init; }

    /// <summary>
    /// A list of key-value pairs that contain metadata for the resource. For more information, see Tag your resources in the IoT Greengrass V2 Developer Guide.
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

    public virtual bool Equals(GetDeploymentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetArn.ValueEquals(other.TargetArn)
            && RevisionId.ValueEquals(other.RevisionId)
            && DeploymentId.ValueEquals(other.DeploymentId)
            && DeploymentName.ValueEquals(other.DeploymentName)
            && DeploymentStatus.ValueEquals(other.DeploymentStatus)
            && IotJobId.ValueEquals(other.IotJobId)
            && IotJobArn.ValueEquals(other.IotJobArn)
            && Components.ValueEquals(other.Components)
            && DeploymentPolicies.ValueEquals(other.DeploymentPolicies)
            && IotJobConfiguration.ValueEquals(other.IotJobConfiguration)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && IsLatestForTarget.ValueEquals(other.IsLatestForTarget)
            && ParentTargetArn.ValueEquals(other.ParentTargetArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetArn);
        hash.AddValue(RevisionId);
        hash.AddValue(DeploymentId);
        hash.AddValue(DeploymentName);
        hash.AddValue(DeploymentStatus);
        hash.AddValue(IotJobId);
        hash.AddValue(IotJobArn);
        hash.AddValue(Components);
        hash.AddValue(DeploymentPolicies);
        hash.AddValue(IotJobConfiguration);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(IsLatestForTarget);
        hash.AddValue(ParentTargetArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
