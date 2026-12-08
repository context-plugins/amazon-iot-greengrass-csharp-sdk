namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetConnectorDefinition operation.
/// </summary>
public sealed record GetConnectorDefinitionRequest
{
    /// <summary>
    /// The ID of the connector definition.
    /// </summary>
    public required string ConnectorDefinitionId { get; init; }
}
