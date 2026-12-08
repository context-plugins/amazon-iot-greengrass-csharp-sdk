namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the GetThingRuntimeConfiguration operation.
/// </summary>
public sealed record GetThingRuntimeConfigurationRequest
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }
}
