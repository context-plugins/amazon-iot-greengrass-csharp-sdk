using System.Net.Http;
using AmazonIotGreengrass.Api;
using AmazonIotGreengrass.Core;
using AmazonIotGreengrass.Core.Configuration;
using AmazonIotGreengrass.Core.Logging;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass;

/// <summary>
/// Generated from AWS's published Smithy model for AWS IoT Greengrass V2. 5 operation(s).
/// </summary>
public sealed class AmazonIotGreengrassClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIotGreengrassClient(HttpClient httpClient, AmazonIotGreengrassClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIotGreengrassClient/2020-11-30 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2020-11-30"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IOT_GREENGRASS_LOG"),
            "AmazonIotGreengrassClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Certificateauthorities Certificateauthorities =>
        field ??= new Certificateauthorities(_rawClient, _server, _auth);

    public Greengrass Greengrass => field ??= new Greengrass(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Role Role => field ??= new Role(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Versions Versions => field ??= new Versions(_rawClient, _server, _auth);
}
