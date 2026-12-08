using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateDeviceDefinition operation.
/// </summary>
public sealed record UpdateDeviceDefinitionRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }

    public GreengrassDefinitionDevicesRequestUpdateDeviceDefinition? Body { get; init; }
}
