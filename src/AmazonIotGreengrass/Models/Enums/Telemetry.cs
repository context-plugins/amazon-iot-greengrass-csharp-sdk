using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// Configure telemetry to be on or off.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Telemetry>))]
public sealed class Telemetry : OpenStringEnum<Telemetry>
{
    private Telemetry(string value) : base(value)
    {
    }

    public static readonly Telemetry On = new("On");

    public static readonly Telemetry Off = new("Off");

    public TResult Match<TResult>(Func<TResult> onOn, Func<TResult> onOff, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == On => onOn(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onOn, Action onOff, Action<string> otherwise)
    {
        if (this == On) onOn();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
