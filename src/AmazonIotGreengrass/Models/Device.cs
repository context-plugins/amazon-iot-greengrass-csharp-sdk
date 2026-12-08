using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record Device
{
    /// <summary>
    /// The ARN of the certificate associated with the device.
    /// </summary>
    [JsonPropertyName("CertificateArn")]
    public required string CertificateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A descriptive or arbitrary ID for the device. This value must be unique within the device definition version. Max length is 128 characters with pattern ''[a-zA-Z0-9:_-]+''.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, the device's local shadow will be automatically synced with the cloud.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SyncShadow")]
    public bool? SyncShadow { get; init; }

    /// <summary>
    /// The thing ARN of the device.
    /// </summary>
    [JsonPropertyName("ThingArn")]
    public required string ThingArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
