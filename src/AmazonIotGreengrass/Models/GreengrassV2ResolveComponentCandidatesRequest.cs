using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GreengrassV2ResolveComponentCandidatesRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public ComponentPlatform? Platform { get; init; }

    /// <summary>
    /// The list of components to resolve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("componentCandidates")]
    public IReadOnlyList<ComponentCandidate>? ComponentCandidates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GreengrassV2ResolveComponentCandidatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Platform.ValueEquals(other.Platform)
            && ComponentCandidates.ValueEquals(other.ComponentCandidates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Platform);
        hash.AddValue(ComponentCandidates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
