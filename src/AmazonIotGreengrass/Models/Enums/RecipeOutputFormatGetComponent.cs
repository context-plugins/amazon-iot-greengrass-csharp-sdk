using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecipeOutputFormatGetComponent>))]
public sealed class RecipeOutputFormatGetComponent : OpenStringEnum<RecipeOutputFormatGetComponent>
{
    private RecipeOutputFormatGetComponent(string value) : base(value)
    {
    }

    public static readonly RecipeOutputFormatGetComponent Json = new("JSON");

    public static readonly RecipeOutputFormatGetComponent Yaml = new("YAML");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onYaml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Yaml => onYaml(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onYaml, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Yaml) onYaml();
        else otherwise(Value);
    }
}
