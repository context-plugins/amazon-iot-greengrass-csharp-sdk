using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record FunctionConfiguration
{
    /// <summary>
    /// The expected encoding type of the input payload for the function. The default is ''json''.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncodingType")]
    public EncodingType? EncodingType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Environment")]
    public FunctionConfigurationEnvironment? Environment { get; init; }

    /// <summary>
    /// The execution arguments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecArgs")]
    public string? ExecArgs { get; init; }

    /// <summary>
    /// The name of the function executable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Executable")]
    public string? Executable { get; init; }

    /// <summary>
    /// The memory size, in KB, which the function requires. This setting is not applicable and should be cleared when you run the Lambda function without containerization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemorySize")]
    public int? MemorySize { get; init; }

    /// <summary>
    /// True if the function is pinned. Pinned means the function is long-lived and starts when the core starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pinned")]
    public bool? Pinned { get; init; }

    /// <summary>
    /// The allowed function execution time, after which Lambda should terminate the function. This timeout still applies to pinned Lambda functions for each request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    /// <summary>
    /// The Lambda runtime supported by Greengrass which is to be used instead of the one specified in the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionRuntimeOverride")]
    public string? FunctionRuntimeOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
