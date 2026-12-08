using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateLoggerDefinitionVersion operation.
/// </summary>
public sealed record CreateLoggerDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the logger definition.
    /// </summary>
    public required string LoggerDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public LoggerDefinitionVersion? Body { get; init; }
}
