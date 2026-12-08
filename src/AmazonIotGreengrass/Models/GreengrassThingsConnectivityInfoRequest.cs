using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GreengrassThingsConnectivityInfoRequest
{
    /// <summary>
    /// The connectivity information for the core device.
    /// </summary>
    [JsonPropertyName("connectivityInfo")]
    public required IReadOnlyList<ConnectivityInfo> ConnectivityInfo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GreengrassThingsConnectivityInfoRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectivityInfo.ValueEquals(other.ConnectivityInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectivityInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
