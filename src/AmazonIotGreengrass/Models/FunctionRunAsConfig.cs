using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record FunctionRunAsConfig
{
    /// <summary>
    /// The group ID whose permissions are used to run a Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gid")]
    public int? Gid { get; init; }

    /// <summary>
    /// The user ID whose permissions are used to run a Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uid")]
    public int? Uid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
