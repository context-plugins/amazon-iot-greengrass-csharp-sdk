using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record BatchDisassociateClientDeviceFromCoreDeviceResponse
{
    /// <summary>
    /// The list of any errors for the entries in the request. Each error entry contains the name of the IoT thing that failed to disassociate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorEntries")]
    public IReadOnlyList<DisassociateClientDeviceFromCoreDeviceErrorEntry>? ErrorEntries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateClientDeviceFromCoreDeviceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorEntries.ValueEquals(other.ErrorEntries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorEntries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
