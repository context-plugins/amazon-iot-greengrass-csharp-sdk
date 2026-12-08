using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GetGroupCertificateAuthorityResponse
{
    /// <summary>
    /// The ARN of the certificate authority for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupCertificateAuthorityArn")]
    public string? GroupCertificateAuthorityArn { get; init; }

    /// <summary>
    /// The ID of the certificate authority for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupCertificateAuthorityId")]
    public string? GroupCertificateAuthorityId { get; init; }

    /// <summary>
    /// The PEM encoded certificate for the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PemEncodedCertificate")]
    public string? PemEncodedCertificate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
