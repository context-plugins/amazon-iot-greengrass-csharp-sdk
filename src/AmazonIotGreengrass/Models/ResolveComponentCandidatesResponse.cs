using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ResolveComponentCandidatesResponse
{
    /// <summary>
    /// A list of components that meet the requirements that you specify in the request. This list includes each component's recipe that you can use to install the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedComponentVersions")]
    public IReadOnlyList<ResolvedComponentVersion>? ResolvedComponentVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResolveComponentCandidatesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResolvedComponentVersions.ValueEquals(other.ResolvedComponentVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResolvedComponentVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
