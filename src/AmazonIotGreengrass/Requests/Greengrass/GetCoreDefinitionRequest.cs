namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetCoreDefinition operation.
/// </summary>
public sealed record GetCoreDefinitionRequest
{
    /// <summary>
    /// The ID of the core definition.
    /// </summary>
    public required string CoreDefinitionId { get; init; }
}
