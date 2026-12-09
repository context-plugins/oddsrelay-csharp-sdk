using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Oddsrelay.Core;
using Oddsrelay.Core.Authentication;
using Oddsrelay.Core.Exceptions;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Request;
using Oddsrelay.Core.Response;
using Oddsrelay.Errors;
using Oddsrelay.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Requests.Service;

namespace Oddsrelay.Api;

/// <summary>
/// Coverage, status, health, liveness and this document.
/// </summary>
public sealed class Service
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Service(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getCoverage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V2CoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One document per region, in two views. <b>Keyless</b> (no <c>Authorization</c> and no <c>x-api-key</c> header): per product, each (venue, sport) <c>live</c> or <c>interrupted_24h</c>, no counts and no times, then <c>markets</c>: per product, the market keys it carries, each one a value its <c>markets</c> filter takes now; the per-address shield only; <c>Cache-Control: public, max-age=60</c> and <c>Vary: Authorization, X-Api-Key, Accept-Encoding</c> on a 200; <c>Access-Control-Allow-Origin: *</c> on every reply, refusals and errors included. <b>Keyed</b> (either header present, even empty: an invalid key is 401): your key's products the region serves, venues with rows now, their <c>events</c> and <c>last_seen</c>; on an account with a scope, only its products and, per product, the venues and sports it admits (markets are not applied: the document has no market grain; a scope that cannot be applied is 503 <c>temporarily_unavailable</c>); free; the flood cap applies. Both: <c>region</c> missing means <c>uk</c>, gzip over 1 kB unless refused, 503 until the first document is built.
    /// </remarks>
    public Task<V2CoverageResponse> GetCoverage(GetCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/coverage"),
            [],
            [new Param("region", request.Region)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V2CoverageResponse>(),
            GetCoverageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader).OrAnonymous(),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getHealth
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Health"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHealthError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each board's <c>processed_at</c>, odds age (<c>age_s</c>) and event <c>count</c>, and a verdict: <c>degraded</c> when a board is past the age bound or cannot be served. Always HTTP 200 whatever the verdict. Free. Plain JSON.
    /// </remarks>
    public Task<Health> GetHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Health>(),
            GetHealthError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.ApiKeyHeader),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getLiveness
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLivenessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Is the service up. KEYLESS and before every other check. <c>text/plain</c>, <c>Cache-Control: no-store</c>: the first line is <c>ok</c> (200) or <c>warming</c> (503), then how many boards can be served and any that cannot. Liveness only: board freshness is <c>/v2/health</c> and <c>/v2/status</c>.
    /// </remarks>
    public Task<string> GetLiveness(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/healthz"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            GetLivenessError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getOpenApi
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOpenApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This OpenAPI document. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. <c>ETag</c> is its SHA-256 (<c>-gz</c> on the gzip copy); 304 on a match; gzip unless refused; <c>Cache-Control: public, max-age=300</c>; <c>Access-Control-Allow-Origin: *</c> on every reply, refusals and errors included. Takes no parameters.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetOpenApi(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/openapi.json"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetOpenApiError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getSpotlight
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Spotlight"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpotlightError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// THE OddsRelay HOME PAGE'S DISPLAY ROUTE, NOT FOR INTEGRATION: build on the matched boards. One live football arbitrage and five back/lay pairs, worked out from the <c>dutching</c> and <c>standard</c> boards. Each arb leg, and each pair's <c>back</c> and <c>lay</c>, carries <c>link</c>: that venue's page for the event as the board carries it, https only, left out where the board has none; no other field holds a link. <c>arb</c>: football <c>h2h</c> only, kick-off at least 10 minutes away, one dutch's back legs covering the home team, <c>Draw</c> and the away team once each at three different bookmakers, rated 100 lay, at most 125 % and still winning after the exchange's commission (5 % on <c>betfair_exchange</c>, 2 % on any other: back × (1 − c) &gt; lay − c), else that outcome shows none; at most one per event, the five with the highest 100 × back ÷ lay, best first; [] when none passes. <c>selection</c> is the outcome's name with its line when the name lacks it (<c>Over 2.5</c>); a racing pair carries <c>venue</c> in place of the teams. <c>generated_at</c> is the older board's <c>processed_at</c>: the data's age (the reply's own time when no board is held). While boards warm it answers <c>arb</c> null and <c>pairs</c> [] in a 200. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. <c>Cache-Control: public, max-age=10</c>; <c>ETag</c> the content label, 304 on a match; <c>Access-Control-Allow-Origin: *</c> on every reply, refusals and errors included. Plain JSON (never gzip).
    /// </remarks>
    public Task<Spotlight> GetSpotlight(GetSpotlightRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/spotlight"),
            [],
            [new Param("region", request.Region)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Spotlight>(),
            GetSpotlightError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getStatus
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Status2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Per product the region serves: <c>ok</c>, <c>slow</c> or <c>stale</c>, judged on each board's odds age (not servable or not held is <c>stale</c>). While boards warm every product reads <c>stale</c> in a 200. KEYLESS: the per-address shield only, a key header is ignored, no token is spent. <c>Cache-Control: public, max-age=10</c> on a 200; <c>Access-Control-Allow-Origin: *</c> on every reply, refusals and errors included. Plain JSON (never gzip).
    /// </remarks>
    public Task<Status2> GetStatus(GetStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/status"),
            [],
            [new Param("region", request.Region)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Status2>(),
            GetStatusError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
