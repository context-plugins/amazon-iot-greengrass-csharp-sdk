namespace AmazonIotGreengrass.Requests.Role;

/// <summary>
/// The inputs of the DisassociateRoleFromGroup operation.
/// </summary>
public sealed record DisassociateRoleFromGroupRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
