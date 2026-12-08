using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ConnectorDefinitionVersion
{
    /// <summary>
    /// A list of references to connectors in this version, with their corresponding configuration settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Connectors")]
    public IReadOnlyList<Connector>? Connectors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorDefinitionVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Connectors.ValueEquals(other.Connectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Connectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
