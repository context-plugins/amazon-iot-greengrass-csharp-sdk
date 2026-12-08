namespace AmazonIotGreengrass.Requests.Certificateauthorities;

/// <summary>
/// The inputs of the CreateGroupCertificateAuthority operation.
/// </summary>
public sealed record CreateGroupCertificateAuthorityRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// A client token used to correlate requests and responses.
    /// </summary>
    public string? XAmznClientToken { get; init; }
}
