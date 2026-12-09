using System.Net.Http;
using Oddsrelay.Api;
using Oddsrelay.Core;
using Oddsrelay.Core.Configuration;
using Oddsrelay.Core.Logging;
using Oddsrelay.Core.Models;

namespace Oddsrelay;

/// <summary>
/// Operations tagged Account across 2 of this provider's published API definitions: oddsrelay-openapi.json, oddsrelay-openapi.json. Each path carries the servers of the definition it was published in., Operations tagged Discovery across 2 of this provider's published API definitions: oddsrelay-openapi.json, oddsrelay-openapi.json. Each path carries the servers of the definition it was published in., The OddsRelay odds API: matched boards, the raw board, discovery, coverage and status, as served at <c>https://api.oddsrelay.io</c>. Every route is <c>GET</c>; a trailing slash is ignored; an unknown path is 404 <c>not_found</c>; any other method is 405 <c>method_not_allowed</c> (a <c>HEAD</c>'s 405 has no body). A request that carries a body (none is read) is answered with <c>Connection: close</c>, and its connection ends. ## Keys
/// Send the key as <c>Authorization: Bearer </c> or <c>x-api-key: </c>, never in the query string. Server keys start <c>or_live_</c>; browser and dashboard keys start <c>or_pub_</c>, answer only calls from their own website's <c>Origin</c> (else 403 <c>origin_not_allowed</c>), and get <c>Access-Control-Allow-Origin</c> echoing that exact origin (never <c>*</c>). A browser's CORS preflight (<c>OPTIONS</c> with an <c>Origin</c>) is answered 204. Keyless routes: <c>/healthz</c>, <c>/v2/status</c>, <c>/v2/spotlight</c>, <c>/v2/coverage</c> without a key header, <c>/v2/openapi.json</c>. ## Order of checks
/// The per-address shield (429 <c>too_many_from_address</c>), the key (401), the account's flood cap (429 <c>too_many_requests</c>), a suspended account (403 <c>account_suspended</c>; <c>/v2/usage</c> still answers), a browser key's website (403), then the route's own checks, each described on its operation. Every refusal is free. ## Tokens
/// One token pool per account, reset monthly; a trial's pool is one-off, so its reset is the trial's end when that comes first. A call's price comes from the request (the product and its filters), never from the reply's size, with one exception: a historical odds file costs <c>regions..historical.file_per_mb</c> for every started 1,000,000 bytes of its size. <c>/v2/pricing</c> publishes the table, <c>quote=true</c> prices any data request for free, and discovery, <c>/v2/usage</c>, <c>/v2/pricing</c>, 304s, replies with no events and every refusal are free. A price above the balance is 402 <c>insufficient_tokens</c>. Every reply to a valid key carries <c>X-Tokens-Cost</c>, plus <c>X-Tokens-Used</c>, <c>-Remaining</c>, <c>-Limit</c> and <c>-Reset</c> whenever the balance is known (<c>unlimited</c> on an unlimited account). ## Flood cap
/// One cap per account, per 10 seconds and per minute (dashboard keys have their own), plus a cap on requests in flight; <c>GET /v2/usage</c> <c>flood_cap</c> gives your account's numbers. Every reply to a valid key after authentication carries <c>X-RateLimit-Limit</c>, <c>-Remaining</c> and <c>-Reset</c> for the window with fewer left; over it is 429 <c>too_many_requests</c> with <c>Retry-After</c>. Poll as often as your cap allows: the per-address caps sit well above an account's, so they refuse floods, never a client inside its own cap. The per-address shield answers 429 <c>too_many_from_address</c>; the front door's own per-address cap answers 429 with <c>Retry-After</c> and an EMPTY body with no <c>code</c>, as does its 502. ## Errors
/// Every JSON error is <c>{"error": {"code", "message", "request_id"}}</c>, plus <c>type</c> on a scope 403, <c>valid</c> on the four unknown-value 400s and on the four <c>*_not_in_plan</c> 403s (<c>bookmaker_not_in_plan</c>, <c>sport_not_in_plan</c>, <c>market_not_in_plan</c>, <c>exchange_not_in_plan</c>: outside your plan's bookmakers or your account's scope; <c>GET /v2/usage</c> shows the scope), <c>products</c> on an <c>unknown_market</c> that another product carries (the products that carry it), the balance fields on 402 and <c>reason</c>/<c>dashboard_url</c> on <c>account_suspended</c>. Branch on <c>code</c>. <c>request_id</c> equals the reply's <c>X-OddsRelay-Request-Id</c> (a 405 carries it in the body only). ## Account scope
/// An account can carry a scope: per product, the sports, markets, bookmakers and exchanges it may read (raw's one <c>bookmakers</c> list names venues of both kinds). A product outside it is 403 <c>not_in_key_scope</c> for every key on the account; a value a call names outside it is 403 <c>sport_not_in_plan</c>, <c>market_not_in_plan</c>, <c>bookmaker_not_in_plan</c> or <c>exchange_not_in_plan</c> with <c>valid</c> (the scope's list for that product), <c>quote=true</c> included; a filter the call leaves out is trimmed to the scope, before the price., Operations tagged Odds across 2 of this provider's published API definitions: oddsrelay-openapi.json, oddsrelay-openapi.json. Each path carries the servers of the definition it was published in., Operations tagged Service across 2 of this provider's published API definitions: oddsrelay-openapi.json, oddsrelay-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class OddsrelayClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public OddsrelayClient(HttpClient httpClient, OddsrelayClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "OddsrelayClient/2026-07-08 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2026-07-08"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ODDSRELAY_LOG"),
            "OddsrelayClient",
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

    /// <summary>
    /// Usage and prices. Free.
    /// </summary>
    public AccountApi AccountApi => field ??= new AccountApi(_rawClient, _server, _auth);

    /// <summary>
    /// Sports, events, venues, regions. Free.
    /// </summary>
    public Discovery Discovery => field ??= new Discovery(_rawClient, _server, _auth);

    /// <summary>
    /// Historical odds, bookmakers and exchanges (<c>bookmakersOnly=true</c>: bookmakers alone): the board as of any instant since 2026-10-17 (nothing before 2026-10-15 is ever served), event histories, closing lines, bulk files. Released a UTC day at a time, the night after it (a later instant is 400 <c>date_out_of_range</c> with <c>latest</c>). Priced in tokens by /v2/pricing <c>regions.uk.historical</c> (an international region: its own <c>regions..historical</c> block). Each of the 20 international codes is its own archive of its own venues: bookmakers, and in <c>ca</c> also STX (<c>stx_ca</c>, Ontario's betting exchange, as /v2/odds/raw serves it there: its back prices under each market's key, its lay prices under <c>_lay</c>; <c>bookmakersOnly=true</c> leaves it out, and a file's <c>bookmakers_only</c> says whether the file holds its rows), recorded from 2026-11-16T05:50Z, the lane's first checkpoint (its first day 2026-11-16: an instant before that day is 400 <c>date_out_of_range</c> with <c>earliest</c> 2026-11-16T00:00:00.000Z, one inside it before the first checkpoint 404 <c>no_history</c>), <c>gr</c> from its switch-on at 2026-11-16T18:19Z (a <c>gr</c> page asked for before it is empty, and free), with uk's tiers, release lag and rules. Exchanges (Betfair Exchange, Smarkets and Matchbook) are recorded from 2026-10-17 (the first whole day is 2026-10-18): each outcome's best back price, best lay price and <c>available</c> (the stake at the best lay) — no ladder, no traded volume; snapshots of an instant from 2026-11-06 17:53 UTC on also carry <c>back_available</c> (the stake at the best back), change rows do not. BETDAQ, which closed on 2026-10-21, is in no answer. The bulk files and the closing lines hold exchanges too (a file's <c>bookmakers_only</c> says whether it holds bookmakers alone). The event <c>id</c> is the only safe join between a bulk file, a history reply and the live routes: a file row's <c>sport_key</c> is the league recorded when the row was cut, a reply's the league the id is served with, and the two can differ.
    /// </summary>
    public HistoricalApi HistoricalApi => field ??= new HistoricalApi(_rawClient, _server, _auth);

    /// <summary>
    /// Matched boards, raw, one event.
    /// </summary>
    public Odds Odds => field ??= new Odds(_rawClient, _server, _auth);

    /// <summary>
    /// Coverage, status, health, liveness and this document.
    /// </summary>
    public Service Service => field ??= new Service(_rawClient, _server, _auth);
}
