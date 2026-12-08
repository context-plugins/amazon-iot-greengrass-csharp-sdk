using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The permission to access the device: read/only (ro) or read/write (rw). Default: ro
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionLambdaDeviceMount>))]
public sealed class PermissionLambdaDeviceMount : OpenStringEnum<PermissionLambdaDeviceMount>
{
    private PermissionLambdaDeviceMount(string value) : base(value)
    {
    }

    public static readonly PermissionLambdaDeviceMount Ro = new("ro");

    public static readonly PermissionLambdaDeviceMount Rw = new("rw");

    public TResult Match<TResult>(Func<TResult> onRo, Func<TResult> onRw, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ro => onRo(),
            _ when this == Rw => onRw(),
            _ => otherwise(Value)
        };

    public void Match(Action onRo, Action onRw, Action<string> otherwise)
    {
        if (this == Ro) onRo();
        else if (this == Rw) onRw();
        else otherwise(Value);
    }
}
