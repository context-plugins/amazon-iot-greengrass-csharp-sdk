using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record IoTJobAbortConfig
{
    /// <summary>
    /// The list of criteria that define when and how to cancel the configuration deployment.
    /// </summary>
    [JsonPropertyName("criteriaList")]
    public required IReadOnlyList<IoTJobAbortCriteria> CriteriaList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IoTJobAbortConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CriteriaList.ValueEquals(other.CriteriaList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CriteriaList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
