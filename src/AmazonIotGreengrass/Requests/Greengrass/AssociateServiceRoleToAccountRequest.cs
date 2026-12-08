using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the AssociateServiceRoleToAccount operation.
/// </summary>
public sealed record AssociateServiceRoleToAccountRequest
{
    public GreengrassServiceroleRequest? Body { get; init; }
}
