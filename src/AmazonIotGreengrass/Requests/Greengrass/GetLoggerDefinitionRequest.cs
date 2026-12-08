namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetLoggerDefinition operation.
/// </summary>
public sealed record GetLoggerDefinitionRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }
}
