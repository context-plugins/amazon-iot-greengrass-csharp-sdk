using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The level of the logs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Level>))]
public sealed class Level : OpenStringEnum<Level>
{
    private Level(string value) : base(value)
    {
    }

    public static readonly Level Debug = new("DEBUG");

    public static readonly Level Info = new("INFO");

    public static readonly Level Warn = new("WARN");

    public static readonly Level Error = new("ERROR");

    public static readonly Level Fatal = new("FATAL");

    public TResult Match<TResult>(Func<TResult> onDebug,
        Func<TResult> onInfo,
        Func<TResult> onWarn,
        Func<TResult> onError,
        Func<TResult> onFatal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debug => onDebug(),
            _ when this == Info => onInfo(),
            _ when this == Warn => onWarn(),
            _ when this == Error => onError(),
            _ when this == Fatal => onFatal(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebug,
        Action onInfo,
        Action onWarn,
        Action onError,
        Action onFatal,
        Action<string> otherwise)
    {
        if (this == Debug) onDebug();
        else if (this == Info) onInfo();
        else if (this == Warn) onWarn();
        else if (this == Error) onError();
        else if (this == Fatal) onFatal();
        else otherwise(Value);
    }
}
