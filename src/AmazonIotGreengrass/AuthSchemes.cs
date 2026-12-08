using AmazonIotGreengrass.Core;
using AmazonIotGreengrass.Core.Authentication;
using AmazonIotGreengrass.Core.Authentication.ApiKey;

namespace AmazonIotGreengrass;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIotGreengrassClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IOT_GREENGRASS_SIGV4"));
    }
}
