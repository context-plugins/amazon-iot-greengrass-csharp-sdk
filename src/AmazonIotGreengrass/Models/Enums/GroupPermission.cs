using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The permissions that the group owner has to the resource. Valid values are ''rw'' (read/write) or ''ro'' (read-only).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupPermission>))]
public sealed class GroupPermission : OpenStringEnum<GroupPermission>
{
    private GroupPermission(string value) : base(value)
    {
    }

    public static readonly GroupPermission Ro = new("ro");

    public static readonly GroupPermission Rw = new("rw");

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
