namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DescribeComponent operation.
/// </summary>
public sealed record DescribeComponentRequest
{
    /// <summary>
    /// The ARN of the component version.
    /// </summary>
    public required string Arn { get; init; }
}
