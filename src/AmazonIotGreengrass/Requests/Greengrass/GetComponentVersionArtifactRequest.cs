using AmazonIotGreengrass.Models.Enums;

namespace AmazonIotGreengrass.Requests.Greengrass;

/// <summary>
/// The inputs of the GetComponentVersionArtifact operation.
/// </summary>
public sealed record GetComponentVersionArtifactRequest
{
    /// <summary>
    /// The ARN of the component version. Specify the ARN of a public or a Lambda component version.
    /// </summary>
    public required string Arn { get; init; }

    /// <summary>
    /// The name of the artifact. You can use the GetComponent operation to download the component recipe, which includes the URI of the artifact. The artifact name is the section of the URI after the scheme. For example, in the artifact URI greengrass:SomeArtifact.zip, the artifact name is SomeArtifact.zip.
    /// </summary>
    public required string ArtifactName { get; init; }

    /// <summary>
    /// Specifies the endpoint to use when getting Amazon S3 pre-signed URLs. All Amazon Web Services Regions except US East (N. Virginia) use REGIONAL in all cases. In the US East (N. Virginia) Region the default is GLOBAL, but you can change it to REGIONAL with this parameter.
    /// </summary>
    public S3EndpointType? S3EndpointType { get; init; }

    /// <summary>
    /// Determines if the Amazon S3 URL returned is a FIPS pre-signed URL endpoint. Specify fips if you want the returned Amazon S3 pre-signed URL to point to an Amazon S3 FIPS endpoint. If you don't specify a value, the default is standard.
    /// </summary>
    public XAmzIotEndpointType? XAmzIotEndpointType { get; init; }
}
