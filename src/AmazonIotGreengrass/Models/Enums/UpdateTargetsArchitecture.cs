using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateTargetsArchitecture>))]
public sealed class UpdateTargetsArchitecture : OpenStringEnum<UpdateTargetsArchitecture>
{
    private UpdateTargetsArchitecture(string value) : base(value)
    {
    }

    public static readonly UpdateTargetsArchitecture Armv6L = new("armv6l");

    public static readonly UpdateTargetsArchitecture Armv7L = new("armv7l");

    public static readonly UpdateTargetsArchitecture X8664 = new("x86_64");

    public static readonly UpdateTargetsArchitecture Aarch64 = new("aarch64");

    public TResult Match<TResult>(Func<TResult> onArmv6L,
        Func<TResult> onArmv7L,
        Func<TResult> onX8664,
        Func<TResult> onAarch64,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Armv6L => onArmv6L(),
            _ when this == Armv7L => onArmv7L(),
            _ when this == X8664 => onX8664(),
            _ when this == Aarch64 => onAarch64(),
            _ => otherwise(Value)
        };

    public void Match(Action onArmv6L, Action onArmv7L, Action onX8664, Action onAarch64, Action<string> otherwise)
    {
        if (this == Armv6L) onArmv6L();
        else if (this == Armv7L) onArmv7L();
        else if (this == X8664) onX8664();
        else if (this == Aarch64) onAarch64();
        else otherwise(Value);
    }
}
