using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the UpdateGroup operation.
/// </summary>
public sealed record UpdateGroupRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    public GreengrassGroupsRequestUpdateGroup? Body { get; init; }
}
