namespace AmazonIotGreengrass.Requests.Certificateauthorities;

/// <summary>
/// The inputs of the GetGroupCertificateAuthority operation.
/// </summary>
public sealed record GetGroupCertificateAuthorityRequest
{
    /// <summary>
    /// The ID of the certificate authority.
    /// </summary>
    public required string CertificateAuthorityId { get; init; }

    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
