using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The failure handling policy for the configuration deployment. This policy defines what to do if the deployment fails. Default: ROLLBACK
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureHandlingPolicy>))]
public sealed class FailureHandlingPolicy : OpenStringEnum<FailureHandlingPolicy>
{
    private FailureHandlingPolicy(string value) : base(value)
    {
    }

    public static readonly FailureHandlingPolicy Rollback = new("ROLLBACK");

    public static readonly FailureHandlingPolicy DoNothing = new("DO_NOTHING");

    public TResult Match<TResult>(Func<TResult> onRollback,
        Func<TResult> onDoNothing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rollback => onRollback(),
            _ when this == DoNothing => onDoNothing(),
            _ => otherwise(Value)
        };

    public void Match(Action onRollback, Action onDoNothing, Action<string> otherwise)
    {
        if (this == Rollback) onRollback();
        else if (this == DoNothing) onDoNothing();
        else otherwise(Value);
    }
}
