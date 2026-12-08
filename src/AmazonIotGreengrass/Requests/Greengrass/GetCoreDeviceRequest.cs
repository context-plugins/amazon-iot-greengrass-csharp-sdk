namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetCoreDevice operation.
/// </summary>
public sealed record GetCoreDeviceRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string CoreDeviceThingName { get; init; }
}
