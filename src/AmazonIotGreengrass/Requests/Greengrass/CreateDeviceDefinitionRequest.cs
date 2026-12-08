using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateDeviceDefinition operation.
/// </summary>
public sealed record CreateDeviceDefinitionRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassDefinitionDevicesRequest? Body { get; init; }
}
