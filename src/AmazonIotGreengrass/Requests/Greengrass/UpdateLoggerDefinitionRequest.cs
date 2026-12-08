using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateLoggerDefinition operation.
/// </summary>
public sealed record UpdateLoggerDefinitionRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }

    public GreengrassDefinitionLoggersRequestUpdateLoggerDefinition? Body { get; init; }
}
