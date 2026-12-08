using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The state of the component version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComponentState>))]
public sealed class ComponentState : OpenStringEnum<ComponentState>
{
    private ComponentState(string value) : base(value)
    {
    }

    public static readonly ComponentState Requested = new("REQUESTED");

    public static readonly ComponentState Initiated = new("INITIATED");

    public static readonly ComponentState Deployable = new("DEPLOYABLE");

    public static readonly ComponentState Failed = new("FAILED");

    public static readonly ComponentState Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onInitiated,
        Func<TResult> onDeployable,
        Func<TResult> onFailed,
        Func<TResult> onDeprecated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Initiated => onInitiated(),
            _ when this == Deployable => onDeployable(),
            _ when this == Failed => onFailed(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onInitiated,
        Action onDeployable,
        Action onFailed,
        Action onDeprecated,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Initiated) onInitiated();
        else if (this == Deployable) onDeployable();
        else if (this == Failed) onFailed();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}
