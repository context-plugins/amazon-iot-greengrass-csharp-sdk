using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateResourceDefinitionVersion operation.
/// </summary>
public sealed record CreateResourceDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the resource definition.
    /// </summary>
    public required string ResourceDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public ResourceDefinitionVersion? Body { get; init; }
}
