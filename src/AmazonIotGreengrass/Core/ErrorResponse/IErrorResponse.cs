using System.Threading;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core.Models;

namespace AmazonIotGreengrass.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
