using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GreengrassV2DeploymentsRequest
{
    /// <summary>
    /// The ARN of the target IoT thing or thing group. When creating a subdeployment, the targetARN can only be a thing group.
    /// </summary>
    [JsonPropertyName("targetArn")]
    public required string TargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentName")]
    public string? DeploymentName { get; init; }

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
    [JsonPropertyName("iotJobConfiguration")]
    public DeploymentIoTJobConfiguration? IotJobConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentPolicies")]
    public DeploymentPolicies? DeploymentPolicies { get; init; }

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

    /// <summary>
    /// A unique, case-sensitive identifier that you can provide to ensure that the request is idempotent. Idempotency means that the request is successfully processed only once, even if you send the request multiple times. When a request succeeds, and you specify the same client token for subsequent successful requests, the IoT Greengrass V2 service returns the successful response that it caches from the previous request. IoT Greengrass V2 caches successful responses for idempotent requests for up to 8 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GreengrassV2DeploymentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetArn.ValueEquals(other.TargetArn)
            && DeploymentName.ValueEquals(other.DeploymentName)
            && Components.ValueEquals(other.Components)
            && IotJobConfiguration.ValueEquals(other.IotJobConfiguration)
            && DeploymentPolicies.ValueEquals(other.DeploymentPolicies)
            && ParentTargetArn.ValueEquals(other.ParentTargetArn)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetArn);
        hash.AddValue(DeploymentName);
        hash.AddValue(Components);
        hash.AddValue(IotJobConfiguration);
        hash.AddValue(DeploymentPolicies);
        hash.AddValue(ParentTargetArn);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
