using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GroupCertificateAuthorityProperties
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
