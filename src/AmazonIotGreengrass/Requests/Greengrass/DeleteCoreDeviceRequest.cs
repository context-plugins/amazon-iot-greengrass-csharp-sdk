namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteCoreDevice operation.
/// </summary>
public sealed record DeleteCoreDeviceRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string CoreDeviceThingName { get; init; }
}
