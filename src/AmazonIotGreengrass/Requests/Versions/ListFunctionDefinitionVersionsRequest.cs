namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the ListFunctionDefinitionVersions operation.
/// </summary>
public sealed record ListFunctionDefinitionVersionsRequest
{
    /// <summary>
    /// The ID of the Lambda function definition.
    /// </summary>
    public required string FunctionDefinitionId { get; init; }

    /// <summary>
    /// The maximum number of results to be returned per request.
    /// </summary>
    public string? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results, or ''null'' if there are no additional results.
    /// </summary>
    public string? NextToken { get; init; }
}
