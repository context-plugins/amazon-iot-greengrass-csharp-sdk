using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateFunctionDefinitionVersion operation.
/// </summary>
public sealed record CreateFunctionDefinitionVersionRequest
{
    /// <summary>
    /// The ID of the Lambda function definition.
    /// </summary>
    public required string FunctionDefinitionId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public FunctionDefinitionVersion? Body { get; init; }
}
