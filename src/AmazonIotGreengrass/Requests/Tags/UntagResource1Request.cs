using System.Collections.Generic;

namespace AmazonIotGreengrass.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource1 operation.
/// </summary>
public sealed record UntagResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// An array of tag keys to delete
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
