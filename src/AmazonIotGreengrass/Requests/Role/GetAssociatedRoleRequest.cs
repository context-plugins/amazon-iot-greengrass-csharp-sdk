namespace AmazonIotGreengrass.Requests.Role;

/// <summary>
/// The inputs of the GetAssociatedRole operation.
/// </summary>
public sealed record GetAssociatedRoleRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
