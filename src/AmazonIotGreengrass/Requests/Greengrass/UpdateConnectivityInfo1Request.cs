using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateConnectivityInfo1 operation.
/// </summary>
public sealed record UpdateConnectivityInfo1Request
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }

    public GreengrassThingsConnectivityInfoRequestUpdateConnectivityInfo? Body { get; init; }
}
