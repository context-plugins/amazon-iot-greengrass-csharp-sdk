namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetFunctionDefinition operation.
/// </summary>
public sealed record GetFunctionDefinitionRequest
{
    /// <summary>
    /// The ID of the Lambda function definition.
    /// </summary>
    public required string FunctionDefinitionId { get; init; }
}
