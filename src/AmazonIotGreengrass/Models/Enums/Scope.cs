using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Private = new("PRIVATE");

    public static readonly Scope Public = new("PUBLIC");

    public TResult Match<TResult>(Func<TResult> onPrivate, Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate, Action onPublic, Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else if (this == Public) onPublic();
        else otherwise(Value);
    }
}
