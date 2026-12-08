using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GreengrassGetConnectivityInfoResponse
{
    /// <summary>
    /// Connectivity info list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectivityInfo")]
    public IReadOnlyList<GreengrassConnectivityInfo>? ConnectivityInfo { get; init; }

    /// <summary>
    /// A message about the connectivity info request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GreengrassGetConnectivityInfoResponse? other)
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
