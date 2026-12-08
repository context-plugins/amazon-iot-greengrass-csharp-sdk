using System;
using System.Text.Json.Serialization;
using AmazonIotGreengrass.Core.Enum;

namespace AmazonIotGreengrass.Models.Enums;

/// <summary>
/// The type of the deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentType>))]
public sealed class DeploymentType : OpenStringEnum<DeploymentType>
{
    private DeploymentType(string value) : base(value)
    {
    }

    public static readonly DeploymentType NewDeployment = new("NewDeployment");

    public static readonly DeploymentType Redeployment = new("Redeployment");

    public static readonly DeploymentType ResetDeployment = new("ResetDeployment");

    public static readonly DeploymentType ForceResetDeployment = new("ForceResetDeployment");

    public TResult Match<TResult>(Func<TResult> onNewDeployment,
        Func<TResult> onRedeployment,
        Func<TResult> onResetDeployment,
        Func<TResult> onForceResetDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NewDeployment => onNewDeployment(),
            _ when this == Redeployment => onRedeployment(),
            _ when this == ResetDeployment => onResetDeployment(),
            _ when this == ForceResetDeployment => onForceResetDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onNewDeployment,
        Action onRedeployment,
        Action onResetDeployment,
        Action onForceResetDeployment,
        Action<string> otherwise)
    {
        if (this == NewDeployment) onNewDeployment();
        else if (this == Redeployment) onRedeployment();
        else if (this == ResetDeployment) onResetDeployment();
        else if (this == ForceResetDeployment) onForceResetDeployment();
        else otherwise(Value);
    }
}
