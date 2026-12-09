namespace Oddsrelay.Requests.Service;

/// <summary>
/// The inputs of the GetSpotlight operation.
/// </summary>
public sealed record GetSpotlightRequest
{
    /// <summary>
    /// ONE lowercase region code (<c>/v2/regions</c> lists yours). Missing means <c>uk</c>: on a data route only when your key covers <c>uk</c>, else 400 <c>region_required</c> naming your account's home region or another code your key reads; on discovery and keyless routes always. A comma list is 400 <c>bad_request</c> on every route but <c>/v2/odds/raw</c> (which reads a list of international codes as one board: see its <c>region</c>); the parameter sent twice or an uppercase code is 400 <c>bad_request</c> on every route; an unknown code, or one with no live bookmaker here, is 404 <c>unknown_region</c>; on a data route, a known code that does not serve the route's product is 403 <c>product_not_in_region</c> instead (<c>standard?region=au</c>).
    /// </summary>
    public string? Region { get; init; }
}
