using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateTargetsOperatingSystem>))]
public sealed class UpdateTargetsOperatingSystem : OpenStringEnum<UpdateTargetsOperatingSystem>
{
    private UpdateTargetsOperatingSystem(string value) : base(value)
    {
    }

    public static readonly UpdateTargetsOperatingSystem Ubuntu = new("ubuntu");

    public static readonly UpdateTargetsOperatingSystem Raspbian = new("raspbian");

    public static readonly UpdateTargetsOperatingSystem AmazonLinux = new("amazon_linux");

    public static readonly UpdateTargetsOperatingSystem Openwrt = new("openwrt");

    public TResult Match<TResult>(Func<TResult> onUbuntu,
        Func<TResult> onRaspbian,
        Func<TResult> onAmazonLinux,
        Func<TResult> onOpenwrt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ubuntu => onUbuntu(),
            _ when this == Raspbian => onRaspbian(),
            _ when this == AmazonLinux => onAmazonLinux(),
            _ when this == Openwrt => onOpenwrt(),
            _ => otherwise(Value)
        };

    public void Match(Action onUbuntu,
        Action onRaspbian,
        Action onAmazonLinux,
        Action onOpenwrt,
        Action<string> otherwise)
    {
        if (this == Ubuntu) onUbuntu();
        else if (this == Raspbian) onRaspbian();
        else if (this == AmazonLinux) onAmazonLinux();
        else if (this == Openwrt) onOpenwrt();
        else otherwise(Value);
    }
}
