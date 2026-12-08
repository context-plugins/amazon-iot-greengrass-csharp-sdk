using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Requests.Certificateauthorities;

/// <summary>
/// The inputs of the UpdateGroupCertificateConfiguration operation.
/// </summary>
public sealed record UpdateGroupCertificateConfigurationRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }

    public GreengrassGroupsCertificateauthoritiesConfigurationExpiryRequest? Body { get; init; }
}
