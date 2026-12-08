using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record ConnectivityInfo
{
    /// <summary>
    /// An ID for the connectivity information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The IP address or DNS address where client devices can connect to an MQTT broker on the Greengrass core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostAddress")]
    public string? HostAddress { get; init; }

    /// <summary>
    /// The port where the MQTT broker operates on the core device. This port is typically 8883, which is the default port for the MQTT broker component that runs on core devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portNumber")]
    public int? PortNumber { get; init; }

    /// <summary>
    /// Additional metadata to provide to client devices that connect to this core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public string? Metadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
