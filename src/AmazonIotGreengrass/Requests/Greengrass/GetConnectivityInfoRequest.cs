namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetConnectivityInfo operation.
/// </summary>
public sealed record GetConnectivityInfoRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string ThingName { get; init; }
}
