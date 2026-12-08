using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Tags;

/// <summary>
/// The inputs of the TagResource1 operation.
/// </summary>
public sealed record TagResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    public GreengrassListTagsForResourceResponse? Body { get; init; }
}
