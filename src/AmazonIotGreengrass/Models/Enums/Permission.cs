using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The permissions that the Lambda function has to the resource. Can be one of ''rw'' (read/write) or ''ro'' (read-only).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Permission>))]
public sealed class Permission : OpenStringEnum<Permission>
{
    private Permission(string value) : base(value)
    {
    }

    public static readonly Permission Ro = new("ro");

    public static readonly Permission Rw = new("rw");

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
