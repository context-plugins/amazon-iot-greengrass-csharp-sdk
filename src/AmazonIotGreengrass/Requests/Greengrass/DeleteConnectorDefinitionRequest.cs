namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteConnectorDefinition operation.
/// </summary>
public sealed record DeleteConnectorDefinitionRequest
{
    /// <summary>
    /// The ID of the connector definition.
    /// </summary>
    public required string ConnectorDefinitionId { get; init; }
}
