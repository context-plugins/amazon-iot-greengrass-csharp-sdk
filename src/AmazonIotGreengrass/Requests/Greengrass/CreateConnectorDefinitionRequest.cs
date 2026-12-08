using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateConnectorDefinition operation.
/// </summary>
public sealed record CreateConnectorDefinitionRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassDefinitionConnectorsRequest? Body { get; init; }
}
