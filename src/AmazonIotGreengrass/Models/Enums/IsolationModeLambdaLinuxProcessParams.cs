using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The isolation mode for the process that contains the Lambda function. The process can run in an isolated runtime environment inside the IoT Greengrass container, or as a regular process outside any container. Default: GreengrassContainer
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IsolationModeLambdaLinuxProcessParams>))]
public sealed class IsolationModeLambdaLinuxProcessParams : OpenStringEnum<IsolationModeLambdaLinuxProcessParams>
{
    private IsolationModeLambdaLinuxProcessParams(string value) : base(value)
    {
    }

    public static readonly IsolationModeLambdaLinuxProcessParams GreengrassContainer = new("GreengrassContainer");

    public static readonly IsolationModeLambdaLinuxProcessParams NoContainer = new("NoContainer");

    public TResult Match<TResult>(Func<TResult> onGreengrassContainer,
        Func<TResult> onNoContainer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreengrassContainer => onGreengrassContainer(),
            _ when this == NoContainer => onNoContainer(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreengrassContainer, Action onNoContainer, Action<string> otherwise)
    {
        if (this == GreengrassContainer) onGreengrassContainer();
        else if (this == NoContainer) onNoContainer();
        else otherwise(Value);
    }
}
