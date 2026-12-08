using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record TelemetryConfiguration
{
    /// <summary>
    /// Synchronization status of the device reported configuration with the desired configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationSyncStatus")]
    public ConfigurationSyncStatus? ConfigurationSyncStatus { get; init; }

    /// <summary>
    /// Configure telemetry to be on or off.
    /// </summary>
    [JsonPropertyName("Telemetry")]
    public required Telemetry Telemetry
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
