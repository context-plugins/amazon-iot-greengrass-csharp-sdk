using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record InstalledComponent
{
    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentName")]
    public string? ComponentName { get; init; }

    /// <summary>
    /// The version of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentVersion")]
    public string? ComponentVersion { get; init; }

    /// <summary>
    /// The lifecycle state of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleState")]
    public LifecycleState? LifecycleState { get; init; }

    /// <summary>
    /// A detailed response about the lifecycle state of the component that explains the reason why a component has an error or is broken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStateDetails")]
    public string? LifecycleStateDetails { get; init; }

    /// <summary>
    /// Whether or not the component is a root component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRoot")]
    public bool? IsRoot { get; init; }

    /// <summary>
    /// The status of how current the data is. This response is based off of component state changes. The status reflects component disruptions and deployments. If a component only sees a configuration update during a deployment, it might not undergo a state change and this status would not be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusChangeTimestamp")]
    public DateTimeOffset? LastStatusChangeTimestamp { get; init; }

    /// <summary>
    /// The last time the Greengrass core device sent a message containing a component's state to the Amazon Web Services Cloud. A component does not need to see a state change for this field to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastReportedTimestamp")]
    public DateTimeOffset? LastReportedTimestamp { get; init; }

    /// <summary>
    /// The most recent deployment source that brought the component to the Greengrass core device. For a thing group deployment or thing deployment, the source will be the ID of the last deployment that contained the component. For local deployments it will be LOCAL. Any deployment will attempt to reinstall currently broken components on the device, which will update the last installation source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastInstallationSource")]
    public string? LastInstallationSource { get; init; }

    /// <summary>
    /// The status codes that indicate the reason for failure whenever the lifecycleState has an error or is in a broken state. Greengrass nucleus v2.8.0 or later is required to get an accurate lifecycleStatusCodes response. This response can be inaccurate in earlier Greengrass nucleus versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatusCodes")]
    public IReadOnlyList<string>? LifecycleStatusCodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstalledComponent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComponentName.ValueEquals(other.ComponentName)
            && ComponentVersion.ValueEquals(other.ComponentVersion)
            && LifecycleState.ValueEquals(other.LifecycleState)
            && LifecycleStateDetails.ValueEquals(other.LifecycleStateDetails)
            && IsRoot.ValueEquals(other.IsRoot)
            && LastStatusChangeTimestamp.ValueEquals(other.LastStatusChangeTimestamp)
            && LastReportedTimestamp.ValueEquals(other.LastReportedTimestamp)
            && LastInstallationSource.ValueEquals(other.LastInstallationSource)
            && LifecycleStatusCodes.ValueEquals(other.LifecycleStatusCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComponentName);
        hash.AddValue(ComponentVersion);
        hash.AddValue(LifecycleState);
        hash.AddValue(LifecycleStateDetails);
        hash.AddValue(IsRoot);
        hash.AddValue(LastStatusChangeTimestamp);
        hash.AddValue(LastReportedTimestamp);
        hash.AddValue(LastInstallationSource);
        hash.AddValue(LifecycleStatusCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
