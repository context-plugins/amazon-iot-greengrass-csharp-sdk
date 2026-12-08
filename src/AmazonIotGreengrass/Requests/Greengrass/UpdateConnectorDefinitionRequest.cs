using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateConnectorDefinition operation.
/// </summary>
public sealed record UpdateConnectorDefinitionRequest
{
    /// <summary>
    /// The ID of the connector definition.
    /// </summary>
    public required string ConnectorDefinitionId { get; init; }

    public GreengrassDefinitionConnectorsRequestUpdateConnectorDefinition? Body { get; init; }
}
