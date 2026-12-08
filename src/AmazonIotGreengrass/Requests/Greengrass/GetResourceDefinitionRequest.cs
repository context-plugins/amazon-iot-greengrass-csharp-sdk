namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetResourceDefinition operation.
/// </summary>
public sealed record GetResourceDefinitionRequest
{
    /// <summary>
    /// The ID of the resource definition.
    /// </summary>
    public required string ResourceDefinitionId { get; init; }
}
