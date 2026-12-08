using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ListGroupCertificateAuthoritiesResponse
{
    /// <summary>
    /// A list of certificate authorities associated with the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupCertificateAuthorities")]
    public IReadOnlyList<GroupCertificateAuthorityProperties>? GroupCertificateAuthorities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListGroupCertificateAuthoritiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupCertificateAuthorities.ValueEquals(other.GroupCertificateAuthorities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupCertificateAuthorities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
