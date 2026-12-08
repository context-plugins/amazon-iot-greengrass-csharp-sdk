using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Extensions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Models;

public record LambdaExecutionParameters
{
    /// <summary>
    /// The list of event sources to which to subscribe to receive work messages. The Lambda function runs when it receives a message from an event source. You can subscribe this function to local publish/subscribe messages and Amazon Web Services IoT Core MQTT messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventSources")]
    public IReadOnlyList<LambdaEventSource>? EventSources { get; init; }

    /// <summary>
    /// The maximum size of the message queue for the Lambda function component. The IoT Greengrass core stores messages in a FIFO (first-in-first-out) queue until it can run the Lambda function to consume each message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxQueueSize")]
    public int? MaxQueueSize { get; init; }

    /// <summary>
    /// The maximum number of instances that a non-pinned Lambda function can run at the same time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxInstancesCount")]
    public int? MaxInstancesCount { get; init; }

    /// <summary>
    /// The maximum amount of time in seconds that a non-pinned Lambda function can idle before the IoT Greengrass Core software stops its process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIdleTimeInSeconds")]
    public int? MaxIdleTimeInSeconds { get; init; }

    /// <summary>
    /// The maximum amount of time in seconds that the Lambda function can process a work item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutInSeconds")]
    public int? TimeoutInSeconds { get; init; }

    /// <summary>
    /// The interval in seconds at which a pinned (also known as long-lived) Lambda function component sends status updates to the Lambda manager component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusTimeoutInSeconds")]
    public int? StatusTimeoutInSeconds { get; init; }

    /// <summary>
    /// Whether or not the Lambda function is pinned, or long-lived. A pinned Lambda function starts when IoT Greengrass starts and keeps running in its own container. A non-pinned Lambda function starts only when it receives a work item and exists after it idles for maxIdleTimeInSeconds. If the function has multiple work items, the IoT Greengrass Core software creates multiple instances of the function. Default: true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pinned")]
    public bool? Pinned { get; init; }

    /// <summary>
    /// The encoding type that the Lambda function supports. Default: json
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputPayloadEncodingType")]
    public InputPayloadEncodingType? InputPayloadEncodingType { get; init; }

    /// <summary>
    /// The list of arguments to pass to the Lambda function when it runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("execArgs")]
    public IReadOnlyList<string>? ExecArgs { get; init; }

    /// <summary>
    /// The map of environment variables that are available to the Lambda function when it runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linuxProcessParams")]
    public LambdaLinuxProcessParams? LinuxProcessParams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaExecutionParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventSources.ValueEquals(other.EventSources)
            && MaxQueueSize.ValueEquals(other.MaxQueueSize)
            && MaxInstancesCount.ValueEquals(other.MaxInstancesCount)
            && MaxIdleTimeInSeconds.ValueEquals(other.MaxIdleTimeInSeconds)
            && TimeoutInSeconds.ValueEquals(other.TimeoutInSeconds)
            && StatusTimeoutInSeconds.ValueEquals(other.StatusTimeoutInSeconds)
            && Pinned.ValueEquals(other.Pinned)
            && InputPayloadEncodingType.ValueEquals(other.InputPayloadEncodingType)
            && ExecArgs.ValueEquals(other.ExecArgs)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && LinuxProcessParams.ValueEquals(other.LinuxProcessParams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventSources);
        hash.AddValue(MaxQueueSize);
        hash.AddValue(MaxInstancesCount);
        hash.AddValue(MaxIdleTimeInSeconds);
        hash.AddValue(TimeoutInSeconds);
        hash.AddValue(StatusTimeoutInSeconds);
        hash.AddValue(Pinned);
        hash.AddValue(InputPayloadEncodingType);
        hash.AddValue(ExecArgs);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(LinuxProcessParams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
