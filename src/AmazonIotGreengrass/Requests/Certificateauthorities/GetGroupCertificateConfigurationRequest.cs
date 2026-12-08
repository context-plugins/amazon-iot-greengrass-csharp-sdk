namespace AmazonIotGreengrass.Requests.Certificateauthorities;

/// <summary>
/// The inputs of the GetGroupCertificateConfiguration operation.
/// </summary>
public sealed record GetGroupCertificateConfigurationRequest
{
    /// <summary>
    /// The ID of the Greengrass group.
    /// </summary>
    public required string GroupId { get; init; }
}
