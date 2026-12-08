namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteDeviceDefinition operation.
/// </summary>
public sealed record DeleteDeviceDefinitionRequest
{
    /// <summary>
    /// The ID of the device definition.
    /// </summary>
    public required string DeviceDefinitionId { get; init; }
}
