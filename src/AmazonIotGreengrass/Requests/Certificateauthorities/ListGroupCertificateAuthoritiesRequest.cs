namespace AmazonIotGreengrass.Requests.Certificateauthorities;

/// <summary>
/// The inputs of the ListGroupCertificateAuthorities operation.
/// </summary>
public sealed record ListGroupCertificateAuthoritiesRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
