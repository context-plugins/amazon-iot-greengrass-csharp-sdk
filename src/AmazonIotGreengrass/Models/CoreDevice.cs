using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record CoreDevice
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coreDeviceThingName")]
    public string? CoreDeviceThingName { get; init; }

    /// <summary>
    /// The status of the core device. Core devices can have the following statuses: HEALTHY – The IoT Greengrass Core software and all components run on the core device without issue. UNHEALTHY – The IoT Greengrass Core software or a component is in a failed state on the core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The time at which the core device's status last updated, expressed in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusUpdateTimestamp")]
    public DateTimeOffset? LastStatusUpdateTimestamp { get; init; }

    /// <summary>
    /// The operating system platform that the core device runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The computer architecture of the core device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("architecture")]
    public string? Architecture { get; init; }

    /// <summary>
    /// The runtime for the core device. The runtime can be: aws_nucleus_classic aws_nucleus_lite
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public string? Runtime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
