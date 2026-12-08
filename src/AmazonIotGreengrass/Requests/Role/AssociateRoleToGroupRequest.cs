using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Role;

/// <summary>
/// The inputs of the AssociateRoleToGroup operation.
/// </summary>
public sealed record AssociateRoleToGroupRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    public GreengrassGroupsRoleRequest? Body { get; init; }
}
