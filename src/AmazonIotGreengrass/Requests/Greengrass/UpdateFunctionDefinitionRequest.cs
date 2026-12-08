using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateFunctionDefinition operation.
/// </summary>
public sealed record UpdateFunctionDefinitionRequest
{
    /// <summary>
    /// The ID of the Lambda function definition.
    /// </summary>
    public required string FunctionDefinitionId { get; init; }

    public GreengrassDefinitionFunctionsRequestUpdateFunctionDefinition? Body { get; init; }
}
