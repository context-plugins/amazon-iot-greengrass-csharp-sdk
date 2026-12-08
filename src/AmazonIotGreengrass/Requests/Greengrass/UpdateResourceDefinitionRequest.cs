using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateResourceDefinition operation.
/// </summary>
public sealed record UpdateResourceDefinitionRequest
{
    /// <summary>
    /// The ID of the resource definition.
    /// </summary>
    public required string ResourceDefinitionId { get; init; }

    public GreengrassDefinitionResourcesRequestUpdateResourceDefinition? Body { get; init; }
}
