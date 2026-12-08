using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateConnectivityInfo operation.
/// </summary>
public sealed record UpdateConnectivityInfoRequest
{
    /// <summary>
    /// The name of the core device. This is also the name of the IoT thing.
    /// </summary>
    public required string ThingName { get; init; }

    public GreengrassThingsConnectivityInfoRequest? Body { get; init; }
}
