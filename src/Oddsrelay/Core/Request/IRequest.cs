using System.Net.Http;

namespace Oddsrelay.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
