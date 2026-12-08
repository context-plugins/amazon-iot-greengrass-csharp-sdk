namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetConnectivityInfo1 operation.
/// </summary>
public sealed record GetConnectivityInfo1Request
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }
}
