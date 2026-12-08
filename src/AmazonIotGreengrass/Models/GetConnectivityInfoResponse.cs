using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GetConnectivityInfoResponse
{
    /// <summary>
    /// The connectivity information for the core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivityInfo")]
    public IReadOnlyList<ConnectivityInfo>? ConnectivityInfo { get; init; }

    /// <summary>
    /// A message about the connectivity information request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetConnectivityInfoResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectivityInfo.ValueEquals(other.ConnectivityInfo)
            && Message.ValueEquals(other.Message)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectivityInfo);
        hash.AddValue(Message);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
