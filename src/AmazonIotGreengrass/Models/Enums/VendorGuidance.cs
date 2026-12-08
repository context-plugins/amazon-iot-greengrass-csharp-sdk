using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The vendor guidance state for the component version. This state indicates whether the component version has any issues that you should consider before you deploy it. The vendor guidance state can be: ACTIVE – This component version is available and recommended for use. DISCONTINUED – This component version has been discontinued by its publisher. You can deploy this component version, but we recommend that you use a different version of this component. DELETED – This component version has been deleted by its publisher, so you can't deploy it. If you have any existing deployments that specify th
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VendorGuidance>))]
public sealed class VendorGuidance : OpenStringEnum<VendorGuidance>
{
    private VendorGuidance(string value) : base(value)
    {
    }

    public static readonly VendorGuidance Active = new("ACTIVE");

    public static readonly VendorGuidance Discontinued = new("DISCONTINUED");

    public static readonly VendorGuidance Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDiscontinued,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Discontinued => onDiscontinued(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDiscontinued, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Discontinued) onDiscontinued();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
