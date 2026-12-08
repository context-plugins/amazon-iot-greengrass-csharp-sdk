using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the BatchAssociateClientDeviceWithCoreDevice operation.
/// </summary>
public sealed record BatchAssociateClientDeviceWithCoreDeviceRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string CoreDeviceThingName { get; init; }

    public GreengrassV2CoreDevicesAssociateClientDevicesRequest? Body { get; init; }
}
