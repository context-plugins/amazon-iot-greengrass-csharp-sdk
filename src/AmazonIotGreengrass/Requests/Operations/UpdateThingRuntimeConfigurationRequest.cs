using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Operations;

/// <summary>
/// The inputs of the UpdateThingRuntimeConfiguration operation.
/// </summary>
public sealed record UpdateThingRuntimeConfigurationRequest
{
    /// <summary>
    /// The thing name.
    /// </summary>
    public required string ThingName { get; init; }

    public GreengrassThingsRuntimeconfigRequest? Body { get; init; }
}
