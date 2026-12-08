using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record FunctionDefaultExecutionConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsolationMode")]
    public IsolationMode? IsolationMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunAs")]
    public FunctionRunAsConfig? RunAs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
