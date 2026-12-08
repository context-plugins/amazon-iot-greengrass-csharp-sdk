using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record CoreDefinitionVersion
{
    /// <summary>
    /// A list of cores in the core definition version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cores")]
    public IReadOnlyList<CoreModel>? Cores { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoreDefinitionVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cores.ValueEquals(other.Cores)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cores);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
