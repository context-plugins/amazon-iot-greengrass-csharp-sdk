using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the BatchDisassociateClientDeviceFromCoreDevice operation.
/// </summary>
public sealed record BatchDisassociateClientDeviceFromCoreDeviceRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string CoreDeviceThingName { get; init; }

    public GreengrassV2CoreDevicesDisassociateClientDevicesRequest? Body { get; init; }
}
