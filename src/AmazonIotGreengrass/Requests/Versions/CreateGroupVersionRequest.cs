using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Versions;

/// <summary>
/// The inputs of the CreateGroupVersion operation.
/// </summary>
public sealed record CreateGroupVersionRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }

    public GroupVersion? Body { get; init; }
}
