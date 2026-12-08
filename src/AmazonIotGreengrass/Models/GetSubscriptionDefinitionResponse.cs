using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GetSubscriptionDefinitionResponse
{
    /// <summary>
    /// The ARN of the definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The time, in milliseconds since the epoch, when the definition was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public string? CreationTimestamp { get; init; }

    /// <summary>
    /// The ID of the definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The time, in milliseconds since the epoch, when the definition was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTimestamp")]
    public string? LastUpdatedTimestamp { get; init; }

    /// <summary>
    /// The ID of the latest version associated with the definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestVersion")]
    public string? LatestVersion { get; init; }

    /// <summary>
    /// The ARN of the latest version associated with the definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestVersionArn")]
    public string? LatestVersionArn { get; init; }

    /// <summary>
    /// The name of the definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Tag(s) attached to the resource arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSubscriptionDefinitionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && Id.ValueEquals(other.Id)
            && LastUpdatedTimestamp.ValueEquals(other.LastUpdatedTimestamp)
            && LatestVersion.ValueEquals(other.LatestVersion)
            && LatestVersionArn.ValueEquals(other.LatestVersionArn)
            && Name.ValueEquals(other.Name)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(Id);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(LatestVersion);
        hash.AddValue(LatestVersionArn);
        hash.AddValue(Name);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
