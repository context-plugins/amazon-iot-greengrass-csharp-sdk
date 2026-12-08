using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record GreengrassUpdatesRequest
{
    [JsonPropertyName("S3UrlSignerRole")]
    public required string S3UrlSignerRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SoftwareToUpdate")]
    public required SoftwareToUpdate SoftwareToUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateAgentLogLevel")]
    public UpdateAgentLogLevel? UpdateAgentLogLevel { get; init; }

    [JsonPropertyName("UpdateTargets")]
    public required IReadOnlyList<string> UpdateTargets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("UpdateTargetsArchitecture")]
    public required UpdateTargetsArchitecture UpdateTargetsArchitecture
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("UpdateTargetsOperatingSystem")]
    public required UpdateTargetsOperatingSystem UpdateTargetsOperatingSystem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GreengrassUpdatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3UrlSignerRole.ValueEquals(other.S3UrlSignerRole)
            && SoftwareToUpdate.ValueEquals(other.SoftwareToUpdate)
            && UpdateAgentLogLevel.ValueEquals(other.UpdateAgentLogLevel)
            && UpdateTargets.ValueEquals(other.UpdateTargets)
            && UpdateTargetsArchitecture.ValueEquals(other.UpdateTargetsArchitecture)
            && UpdateTargetsOperatingSystem.ValueEquals(other.UpdateTargetsOperatingSystem)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3UrlSignerRole);
        hash.AddValue(SoftwareToUpdate);
        hash.AddValue(UpdateAgentLogLevel);
        hash.AddValue(UpdateTargets);
        hash.AddValue(UpdateTargetsArchitecture);
        hash.AddValue(UpdateTargetsOperatingSystem);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
