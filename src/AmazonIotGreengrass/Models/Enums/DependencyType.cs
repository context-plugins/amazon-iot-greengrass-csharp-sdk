using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The type of this dependency. Choose from the following options: SOFT – The component doesn't restart if the dependency changes state. HARD – The component restarts if the dependency changes state. Default: HARD
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DependencyType>))]
public sealed class DependencyType : OpenStringEnum<DependencyType>
{
    private DependencyType(string value) : base(value)
    {
    }

    public static readonly DependencyType Hard = new("HARD");

    public static readonly DependencyType Soft = new("SOFT");

    public TResult Match<TResult>(Func<TResult> onHard, Func<TResult> onSoft, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hard => onHard(),
            _ when this == Soft => onSoft(),
            _ => otherwise(Value)
        };

    public void Match(Action onHard, Action onSoft, Action<string> otherwise)
    {
        if (this == Hard) onHard();
        else if (this == Soft) onSoft();
        else otherwise(Value);
    }
}
