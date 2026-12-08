using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the CreateLoggerDefinition operation.
/// </summary>
public sealed record CreateLoggerDefinitionRequest
{
    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GreengrassDefinitionLoggersRequest? Body { get; init; }
}
