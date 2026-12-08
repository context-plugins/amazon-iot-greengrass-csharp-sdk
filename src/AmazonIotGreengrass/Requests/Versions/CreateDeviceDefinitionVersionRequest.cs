using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateDeviceDefinitionVersion operation.
/// </summary>
public sealed record CreateDeviceDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public DeviceDefinitionVersion? Body { get; init; }
}
