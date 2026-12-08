namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteLoggerDefinition operation.
/// </summary>
public sealed record DeleteLoggerDefinitionRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }
}
