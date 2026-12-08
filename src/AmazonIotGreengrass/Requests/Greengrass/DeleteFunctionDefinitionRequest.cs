namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteFunctionDefinition operation.
/// </summary>
public sealed record DeleteFunctionDefinitionRequest
{
    /// <summary>
    /// The ID of the Lambda function definition.
    /// </summary>
    public required string FunctionDefinitionId { get; init; }
}
