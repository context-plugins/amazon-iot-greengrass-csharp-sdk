using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record LambdaDeviceMount
{
    /// <summary>
    /// The mount path for the device in the file system.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permission to access the device: read/only (ro) or read/write (rw). Default: ro
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permission")]
    public PermissionLambdaDeviceMount? Permission { get; init; }

    /// <summary>
    /// Whether or not to add the component's system user as an owner of the device. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addGroupOwner")]
    public bool? AddGroupOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
