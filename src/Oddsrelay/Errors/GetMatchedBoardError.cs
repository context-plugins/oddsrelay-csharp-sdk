using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class GetMatchedBoardError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error401> _error401Value;

    private readonly Optional<Error402> _error402Value;

    private readonly Optional<Error403OddsRelayDiscoveryApi> _error403OddsRelayDiscoveryApiValue;

    private readonly Optional<Error404> _error404Value;

    private readonly Optional<Error429OddsRelayDiscoveryApi> _error429OddsRelayDiscoveryApiValue;

    private readonly Optional<Error500> _error500Value;

    private readonly Optional<Error503OddsRelayDiscoveryApi> _error503OddsRelayDiscoveryApiValue;

    private readonly Optional<RawError> _noContentValue;

    private GetMatchedBoardError(Optional<Error400> error400Value,
        Optional<Error401> error401Value,
        Optional<Error402> error402Value,
        Optional<Error403OddsRelayDiscoveryApi> error403OddsRelayDiscoveryApiValue,
        Optional<Error404> error404Value,
        Optional<Error429OddsRelayDiscoveryApi> error429OddsRelayDiscoveryApiValue,
        Optional<Error500> error500Value,
        Optional<Error503OddsRelayDiscoveryApi> error503OddsRelayDiscoveryApiValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error401Value = error401Value;
        _error402Value = error402Value;
        _error403OddsRelayDiscoveryApiValue = error403OddsRelayDiscoveryApiValue;
        _error404Value = error404Value;
        _error429OddsRelayDiscoveryApiValue = error429OddsRelayDiscoveryApiValue;
        _error500Value = error500Value;
        _error503OddsRelayDiscoveryApiValue = error503OddsRelayDiscoveryApiValue;
        _noContentValue = noContentValue;
    }

    private static GetMatchedBoardError AsError400(Error400 value) =>
        new(
            Optional<Error400>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError401(Error401 value) =>
        new(
            default,
            Optional<Error401>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError402(Error402 value) =>
        new(
            default,
            default,
            Optional<Error402>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError403OddsRelayDiscoveryApi(Error403OddsRelayDiscoveryApi value) =>
        new(
            default,
            default,
            default,
            Optional<Error403OddsRelayDiscoveryApi>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError404(Error404 value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<Error404>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError429OddsRelayDiscoveryApi(Error429OddsRelayDiscoveryApi value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<Error429OddsRelayDiscoveryApi>.Some(value),
            default,
            default,
            default,
            default);

    private static GetMatchedBoardError AsError500(Error500 value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Error500>.Some(value),
            default,
            default,
            default);

    private static GetMatchedBoardError AsError503OddsRelayDiscoveryApi(Error503OddsRelayDiscoveryApi value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<Error503OddsRelayDiscoveryApi>.Some(value),
            default,
            default);

    private static GetMatchedBoardError AsNoContent(RawError value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<RawError>.Some(value),
            default);

    private static GetMatchedBoardError AsFallback(RawError value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError401([NotNullWhen(true)] out Error401? value) => _error401Value.TryGetValue(out value);

    public bool TryGetError402([NotNullWhen(true)] out Error402? value) => _error402Value.TryGetValue(out value);

    public bool TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value) =>
        _error403OddsRelayDiscoveryApiValue.TryGetValue(out value);

    public bool TryGetError404([NotNullWhen(true)] out Error404? value) => _error404Value.TryGetValue(out value);

    public bool TryGetError429OddsRelayDiscoveryApi([NotNullWhen(true)] out Error429OddsRelayDiscoveryApi? value) =>
        _error429OddsRelayDiscoveryApiValue.TryGetValue(out value);

    public bool TryGetError500([NotNullWhen(true)] out Error500? value) => _error500Value.TryGetValue(out value);

    public bool TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value) =>
        _error503OddsRelayDiscoveryApiValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error401, TResult> onError401,
        Func<Error402, TResult> onError402,
        Func<Error403OddsRelayDiscoveryApi, TResult> onError403OddsRelayDiscoveryApi,
        Func<Error404, TResult> onError404,
        Func<Error429OddsRelayDiscoveryApi, TResult> onError429OddsRelayDiscoveryApi,
        Func<Error500, TResult> onError500,
        Func<Error503OddsRelayDiscoveryApi, TResult> onError503OddsRelayDiscoveryApi,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError401(out var error401Value) => onError401(error401Value),
            _ when TryGetError402(out var error402Value) => onError402(error402Value),
            _ when TryGetError403OddsRelayDiscoveryApi(
                out var error403OddsRelayDiscoveryApiValue) => onError403OddsRelayDiscoveryApi(
                error403OddsRelayDiscoveryApiValue),
            _ when TryGetError404(out var error404Value) => onError404(error404Value),
            _ when TryGetError429OddsRelayDiscoveryApi(
                out var error429OddsRelayDiscoveryApiValue) => onError429OddsRelayDiscoveryApi(
                error429OddsRelayDiscoveryApiValue),
            _ when TryGetError500(out var error500Value) => onError500(error500Value),
            _ when TryGetError503OddsRelayDiscoveryApi(
                out var error503OddsRelayDiscoveryApiValue) => onError503OddsRelayDiscoveryApi(
                error503OddsRelayDiscoveryApiValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetMatchedBoardError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error401> onError401,
        Action<Error402> onError402,
        Action<Error403OddsRelayDiscoveryApi> onError403OddsRelayDiscoveryApi,
        Action<Error404> onError404,
        Action<Error429OddsRelayDiscoveryApi> onError429OddsRelayDiscoveryApi,
        Action<Error500> onError500,
        Action<Error503OddsRelayDiscoveryApi> onError503OddsRelayDiscoveryApi,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError401(out var error401Value)) onError401(error401Value);
        else if (TryGetError402(out var error402Value)) onError402(error402Value);
        else if (TryGetError403OddsRelayDiscoveryApi(
            out var error403OddsRelayDiscoveryApiValue)) onError403OddsRelayDiscoveryApi(
            error403OddsRelayDiscoveryApiValue);
        else if (TryGetError404(out var error404Value)) onError404(error404Value);
        else if (TryGetError429OddsRelayDiscoveryApi(
            out var error429OddsRelayDiscoveryApiValue)) onError429OddsRelayDiscoveryApi(
            error429OddsRelayDiscoveryApiValue);
        else if (TryGetError500(out var error500Value)) onError500(error500Value);
        else if (TryGetError503OddsRelayDiscoveryApi(
            out var error503OddsRelayDiscoveryApiValue)) onError503OddsRelayDiscoveryApi(
            error503OddsRelayDiscoveryApiValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetMatchedBoardError)} holds no value.");
    }

    private static Task<GetMatchedBoardError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error400>().As(AsError400),
            401 => response.Json<Error401>().As(AsError401),
            402 => response.Json<Error402>().As(AsError402),
            403 => response.Json<Error403OddsRelayDiscoveryApi>().As(AsError403OddsRelayDiscoveryApi),
            404 => response.Json<Error404>().As(AsError404),
            429 => response.Json<Error429OddsRelayDiscoveryApi>().As(AsError429OddsRelayDiscoveryApi),
            500 => response.Json<Error500>().As(AsError500),
            502 => response.RawBody().As(AsNoContent),
            503 => response.Json<Error503OddsRelayDiscoveryApi>().As(AsError503OddsRelayDiscoveryApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetMatchedBoardError> Response { get; } = new(Create);
}
