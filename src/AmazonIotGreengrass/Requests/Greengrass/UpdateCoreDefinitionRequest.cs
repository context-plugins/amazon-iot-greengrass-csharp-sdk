using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateCoreDefinition operation.
/// </summary>
public sealed record UpdateCoreDefinitionRequest
{
    /// <summary>
    /// The ID of the core definition.
    /// </summary>
    public required string CoreDefinitionId { get; init; }

    public GreengrassDefinitionCoresRequestUpdateCoreDefinition? Body { get; init; }
}
