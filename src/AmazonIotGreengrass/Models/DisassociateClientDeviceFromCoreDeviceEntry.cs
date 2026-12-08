using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record DisassociateClientDeviceFromCoreDeviceEntry
{
    /// <summary>
    /// The name of the IoT thing that represents the client device to disassociate.
    /// </summary>
    [JsonPropertyName("thingName")]
    public required string ThingName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
