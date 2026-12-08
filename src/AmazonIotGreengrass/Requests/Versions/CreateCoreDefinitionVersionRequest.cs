using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateCoreDefinitionVersion operation.
/// </summary>
public sealed record CreateCoreDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the core definition.
    /// </summary>
    public required string CoreDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public CoreDefinitionVersion? Body { get; init; }
}
