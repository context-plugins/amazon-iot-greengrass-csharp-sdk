using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateResourceDefinition operation.
/// </summary>
public sealed record CreateResourceDefinitionRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassDefinitionResourcesRequest? Body { get; init; }
}
