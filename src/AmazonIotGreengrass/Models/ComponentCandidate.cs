using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ComponentCandidate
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
    /// The version requirements for the component's dependencies. Greengrass core devices get the version requirements from component recipes. IoT Greengrass V2 uses semantic version constraints. For more information, see Semantic Versioning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionRequirements")]
    public IReadOnlyDictionary<string, string>? VersionRequirements
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComponentCandidate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComponentName.ValueEquals(other.ComponentName)
            && ComponentVersion.ValueEquals(other.ComponentVersion)
            && VersionRequirements.ValueEquals(other.VersionRequirements)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComponentName);
        hash.AddValue(ComponentVersion);
        hash.AddValue(VersionRequirements);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
