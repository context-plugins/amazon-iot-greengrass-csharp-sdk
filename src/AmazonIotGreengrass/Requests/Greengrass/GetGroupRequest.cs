namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetGroup operation.
/// </summary>
public sealed record GetGroupRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
