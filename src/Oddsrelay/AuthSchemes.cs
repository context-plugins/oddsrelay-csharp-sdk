using Oddsrelay.Core;
using Oddsrelay.Core.Authentication;
using Oddsrelay.Core.Authentication.ApiKey;
using Oddsrelay.Core.Authentication.Bearer;

namespace Oddsrelay;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme ApiKeyHeader { get; }

    public AuthSchemes(OddsrelayClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("ODDSRELAY_BEARER_AUTH"));
        ApiKeyHeader =
            ApiKeyHeaderScheme.Create(
                "ApiKeyHeader",
                "x-api-key",
                options.ApiKeyHeaderProvider,
                options.ApiKeyHeader ?? EnvironmentVariables.Get("ODDSRELAY_API_KEY_HEADER"));
    }
}
