using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IsolationMode>))]
public sealed class IsolationMode : OpenStringEnum<IsolationMode>
{
    private IsolationMode(string value) : base(value)
    {
    }

    public static readonly IsolationMode GreengrassContainer = new("GreengrassContainer");

    public static readonly IsolationMode NoContainer = new("NoContainer");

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
