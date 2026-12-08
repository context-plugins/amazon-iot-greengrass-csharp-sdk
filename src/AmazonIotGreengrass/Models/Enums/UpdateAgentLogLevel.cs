using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateAgentLogLevel>))]
public sealed class UpdateAgentLogLevel : OpenStringEnum<UpdateAgentLogLevel>
{
    private UpdateAgentLogLevel(string value) : base(value)
    {
    }

    public static readonly UpdateAgentLogLevel None = new("NONE");

    public static readonly UpdateAgentLogLevel Trace = new("TRACE");

    public static readonly UpdateAgentLogLevel Debug = new("DEBUG");

    public static readonly UpdateAgentLogLevel Verbose = new("VERBOSE");

    public static readonly UpdateAgentLogLevel Info = new("INFO");

    public static readonly UpdateAgentLogLevel Warn = new("WARN");

    public static readonly UpdateAgentLogLevel Error = new("ERROR");

    public static readonly UpdateAgentLogLevel Fatal = new("FATAL");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onTrace,
        Func<TResult> onDebug,
        Func<TResult> onVerbose,
        Func<TResult> onInfo,
        Func<TResult> onWarn,
        Func<TResult> onError,
        Func<TResult> onFatal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Trace => onTrace(),
            _ when this == Debug => onDebug(),
            _ when this == Verbose => onVerbose(),
            _ when this == Info => onInfo(),
            _ when this == Warn => onWarn(),
            _ when this == Error => onError(),
            _ when this == Fatal => onFatal(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onTrace,
        Action onDebug,
        Action onVerbose,
        Action onInfo,
        Action onWarn,
        Action onError,
        Action onFatal,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Trace) onTrace();
        else if (this == Debug) onDebug();
        else if (this == Verbose) onVerbose();
        else if (this == Info) onInfo();
        else if (this == Warn) onWarn();
        else if (this == Error) onError();
        else if (this == Fatal) onFatal();
        else otherwise(Value);
    }
}
