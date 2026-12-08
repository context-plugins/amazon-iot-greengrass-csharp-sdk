using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record UpdateGroupCertificateConfigurationResponse
{
    /// <summary>
    /// The amount of time remaining before the certificate authority expires, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateAuthorityExpiryInMilliseconds")]
    public string? CertificateAuthorityExpiryInMilliseconds { get; init; }

    /// <summary>
    /// The amount of time remaining before the certificate expires, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateExpiryInMilliseconds")]
    public string? CertificateExpiryInMilliseconds { get; init; }

    /// <summary>
    /// The ID of the group certificate configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
