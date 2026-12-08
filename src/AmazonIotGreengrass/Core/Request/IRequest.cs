using System.Net.Http;

namespace AmazonIotGreengrass.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
