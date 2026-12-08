namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the DeleteComponent operation.
/// </summary>
public sealed record DeleteComponentRequest
{
    /// <summary>
    /// The ARN of the component version.
    /// </summary>
    public required string Arn { get; init; }
}
