using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ResourceDefinitionVersion
{
    /// <summary>
    /// A list of resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<Resource>? Resources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceDefinitionVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Resources.ValueEquals(other.Resources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Resources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
