using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class GetSpotlightError : ApiError
{
    private readonly Optional<Error4032> _error4032Value;

    private readonly Optional<Error4042> _error4042Value;

    private readonly Optional<Error500Error> _error500ErrorValue;

    private readonly Optional<Error503> _error503Value;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<V2Spotlight400ErrorGetSpotlight> _v2Spotlight400ErrorGetSpotlightValue;

    private GetSpotlightError(Optional<Error4032> error4032Value,
        Optional<Error4042> error4042Value,
        Optional<Error500Error> error500ErrorValue,
        Optional<Error503> error503Value,
        Optional<RawError> noContentValue,
        Optional<V2Spotlight400ErrorGetSpotlight> v2Spotlight400ErrorGetSpotlightValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error4032Value = error4032Value;
        _error4042Value = error4042Value;
        _error500ErrorValue = error500ErrorValue;
        _error503Value = error503Value;
        _noContentValue = noContentValue;
        _v2Spotlight400ErrorGetSpotlightValue = v2Spotlight400ErrorGetSpotlightValue;
    }

    private static GetSpotlightError AsError4032(Error4032 value) =>
        new(Optional<Error4032>.Some(value), default, default, default, default, default, default);

    private static GetSpotlightError AsError4042(Error4042 value) =>
        new(default, Optional<Error4042>.Some(value), default, default, default, default, default);

    private static GetSpotlightError AsError500Error(Error500Error value) =>
        new(default, default, Optional<Error500Error>.Some(value), default, default, default, default);

    private static GetSpotlightError AsError503(Error503 value) =>
        new(default, default, default, Optional<Error503>.Some(value), default, default, default);

    private static GetSpotlightError AsNoContent(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value), default, default);

    private static GetSpotlightError AsV2Spotlight400ErrorGetSpotlight(V2Spotlight400ErrorGetSpotlight value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<V2Spotlight400ErrorGetSpotlight>.Some(value),
            default);

    private static GetSpotlightError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError4032([NotNullWhen(true)] out Error4032? value) => _error4032Value.TryGetValue(out value);

    public bool TryGetError4042([NotNullWhen(true)] out Error4042? value) => _error4042Value.TryGetValue(out value);

    public bool TryGetError500Error([NotNullWhen(true)] out Error500Error? value) =>
        _error500ErrorValue.TryGetValue(out value);

    public bool TryGetError503([NotNullWhen(true)] out Error503? value) => _error503Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetV2Spotlight400ErrorGetSpotlight([NotNullWhen(true)] out V2Spotlight400ErrorGetSpotlight? value) =>
        _v2Spotlight400ErrorGetSpotlightValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error4032, TResult> onError4032,
        Func<Error4042, TResult> onError4042,
        Func<Error500Error, TResult> onError500Error,
        Func<Error503, TResult> onError503,
        Func<RawError, TResult> onNoContent,
        Func<V2Spotlight400ErrorGetSpotlight, TResult> onV2Spotlight400ErrorGetSpotlight,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError4032(out var error4032Value) => onError4032(error4032Value),
            _ when TryGetError4042(out var error4042Value) => onError4042(error4042Value),
            _ when TryGetError500Error(out var error500ErrorValue) => onError500Error(error500ErrorValue),
            _ when TryGetError503(out var error503Value) => onError503(error503Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetV2Spotlight400ErrorGetSpotlight(
                out var v2Spotlight400ErrorGetSpotlightValue) => onV2Spotlight400ErrorGetSpotlight(
                v2Spotlight400ErrorGetSpotlightValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetSpotlightError)} holds no value.")
        };

    public void Match(Action<Error4032> onError4032,
        Action<Error4042> onError4042,
        Action<Error500Error> onError500Error,
        Action<Error503> onError503,
        Action<RawError> onNoContent,
        Action<V2Spotlight400ErrorGetSpotlight> onV2Spotlight400ErrorGetSpotlight,
        Action<RawError> otherwise)
    {
        if (TryGetError4032(out var error4032Value)) onError4032(error4032Value);
        else if (TryGetError4042(out var error4042Value)) onError4042(error4042Value);
        else if (TryGetError500Error(out var error500ErrorValue)) onError500Error(error500ErrorValue);
        else if (TryGetError503(out var error503Value)) onError503(error503Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetV2Spotlight400ErrorGetSpotlight(
            out var v2Spotlight400ErrorGetSpotlightValue)) onV2Spotlight400ErrorGetSpotlight(
            v2Spotlight400ErrorGetSpotlightValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetSpotlightError)} holds no value.");
    }

    private static Task<GetSpotlightError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<V2Spotlight400ErrorGetSpotlight>().As(AsV2Spotlight400ErrorGetSpotlight),
            404 => response.Json<Error4042>().As(AsError4042),
            429 => response.Json<Error4032>().As(AsError4032),
            500 => response.Json<Error500Error>().As(AsError500Error),
            502 => response.RawBody().As(AsNoContent),
            503 => response.Json<Error503>().As(AsError503),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetSpotlightError> Response { get; } = new(Create);
}
