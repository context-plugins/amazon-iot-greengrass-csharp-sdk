using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record GetCoreDeviceResponse
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coreDeviceThingName")]
    public string? CoreDeviceThingName { get; init; }

    /// <summary>
    /// The version of the IoT Greengrass Core software that the core device runs. This version is equivalent to the version of the Greengrass nucleus component that runs on the core device. For more information, see the Greengrass nucleus component in the IoT Greengrass V2 Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coreVersion")]
    public string? CoreVersion { get; init; }

    /// <summary>
    /// The operating system platform that the core device runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The computer architecture of the core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The runtime for the core device. The runtime can be: aws_nucleus_classic aws_nucleus_lite
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    /// <summary>
    /// The status of the core device. The core device status can be: HEALTHY – The IoT Greengrass Core software and all components run on the core device without issue. UNHEALTHY – The IoT Greengrass Core software or a component is in a failed state on the core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetCoreDeviceResponse? Status { get; init; }

    /// <summary>
    /// The time at which the core device's status last updated, expressed in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusUpdateTimestamp")]
    public DateTimeOffset? LastStatusUpdateTimestamp { get; init; }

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

    public virtual bool Equals(GetCoreDeviceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoreDeviceThingName.ValueEquals(other.CoreDeviceThingName)
            && CoreVersion.ValueEquals(other.CoreVersion)
            && Platform.ValueEquals(other.Platform)
            && Architecture.ValueEquals(other.Architecture)
            && Runtime.ValueEquals(other.Runtime)
            && Status.ValueEquals(other.Status)
            && LastStatusUpdateTimestamp.ValueEquals(other.LastStatusUpdateTimestamp)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoreDeviceThingName);
        hash.AddValue(CoreVersion);
        hash.AddValue(Platform);
        hash.AddValue(Architecture);
        hash.AddValue(Runtime);
        hash.AddValue(Status);
        hash.AddValue(LastStatusUpdateTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
