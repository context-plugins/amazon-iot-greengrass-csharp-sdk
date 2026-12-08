using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record LambdaContainerParams
{
    /// <summary>
    /// The memory size of the container, expressed in kilobytes. Default: 16384 (16 MB)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memorySizeInKB")]
    public int? MemorySizeInKb { get; init; }

    /// <summary>
    /// Whether or not the container can read information from the device's /sys folder. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mountROSysfs")]
    public bool? MountRoSysfs { get; init; }

    /// <summary>
    /// The list of volumes that the container can access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumes")]
    public IReadOnlyList<LambdaVolumeMount>? Volumes { get; init; }

    /// <summary>
    /// The list of system devices that the container can access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IReadOnlyList<LambdaDeviceMount>? Devices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaContainerParams? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemorySizeInKb.ValueEquals(other.MemorySizeInKb)
            && MountRoSysfs.ValueEquals(other.MountRoSysfs)
            && Volumes.ValueEquals(other.Volumes)
            && Devices.ValueEquals(other.Devices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemorySizeInKb);
        hash.AddValue(MountRoSysfs);
        hash.AddValue(Volumes);
        hash.AddValue(Devices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
