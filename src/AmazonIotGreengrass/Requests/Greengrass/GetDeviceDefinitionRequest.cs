namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetDeviceDefinition operation.
/// </summary>
public sealed record GetDeviceDefinitionRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }
}
