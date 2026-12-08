using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record LambdaVolumeMount
{
    /// <summary>
    /// The path to the physical volume in the file system.
    /// </summary>
    [JsonPropertyName("sourcePath")]
    public required string SourcePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path to the logical volume in the file system.
    /// </summary>
    [JsonPropertyName("destinationPath")]
    public required string DestinationPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permission to access the volume: read/only (ro) or read/write (rw). Default: ro
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permission")]
    public PermissionLambdaVolumeMount? Permission { get; init; }

    /// <summary>
    /// Whether or not to add the IoT Greengrass user group as an owner of the volume. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addGroupOwner")]
    public bool? AddGroupOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
