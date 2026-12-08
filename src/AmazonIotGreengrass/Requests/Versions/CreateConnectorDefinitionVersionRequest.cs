using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateConnectorDefinitionVersion operation.
/// </summary>
public sealed record CreateConnectorDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the connector definition.
    /// </summary>
    public required string ConnectorDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public ConnectorDefinitionVersion? Body { get; init; }
}
