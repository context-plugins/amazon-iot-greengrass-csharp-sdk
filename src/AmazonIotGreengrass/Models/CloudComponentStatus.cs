using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record CloudComponentStatus
{
    /// <summary>
    /// The state of the component version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentState")]
    public ComponentState? ComponentState { get; init; }

    /// <summary>
    /// A message that communicates details, such as errors, about the status of the component version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// A dictionary of errors that communicate why the component version is in an error state. For example, if IoT Greengrass can't access an artifact for the component version, then errors contains the artifact's URI as a key, and the error message as the value for that key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyDictionary<string, string>? Errors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The vendor guidance state for the component version. This state indicates whether the component version has any issues that you should consider before you deploy it. The vendor guidance state can be: ACTIVE – This component version is available and recommended for use. DISCONTINUED – This component version has been discontinued by its publisher. You can deploy this component version, but we recommend that you use a different version of this component. DELETED – This component version has been deleted by its publisher, so you can't deploy it. If you have any existing deployments that specify th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorGuidance")]
    public VendorGuidance? VendorGuidance { get; init; }

    /// <summary>
    /// A message that communicates details about the vendor guidance state of the component version. This message communicates why a component version is discontinued or deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorGuidanceMessage")]
    public string? VendorGuidanceMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudComponentStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComponentState.ValueEquals(other.ComponentState)
            && Message.ValueEquals(other.Message)
            && Errors.ValueEquals(other.Errors)
            && VendorGuidance.ValueEquals(other.VendorGuidance)
            && VendorGuidanceMessage.ValueEquals(other.VendorGuidanceMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComponentState);
        hash.AddValue(Message);
        hash.AddValue(Errors);
        hash.AddValue(VendorGuidance);
        hash.AddValue(VendorGuidanceMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
