using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record GreengrassGroupsCertificateauthoritiesConfigurationExpiryRequest
{
    /// <summary>
    /// The amount of time remaining before the certificate expires, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateExpiryInMilliseconds")]
    public string? CertificateExpiryInMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
