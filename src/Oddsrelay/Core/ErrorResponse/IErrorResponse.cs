using System.Threading;
using System.Threading.Tasks;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
