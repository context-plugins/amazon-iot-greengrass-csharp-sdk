using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Models;

public record Function
{
    /// <summary>
    /// The ARN of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionArn")]
    public string? FunctionArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionConfiguration")]
    public FunctionConfiguration? FunctionConfiguration { get; init; }

    /// <summary>
    /// A descriptive or arbitrary ID for the function. This value must be unique within the function definition version. Max length is 128 characters with pattern ''[a-zA-Z0-9:_-]+''.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
