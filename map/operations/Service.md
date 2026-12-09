<!-- Generated file — do not edit; regenerated with the SDK. -->

# Service — operations

Accessor: `client.Service` · Source: `src/Oddsrelay/Api/Service.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCoverage

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader` OR anonymous
- **Signature**: `GetCoverage(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`
- **Returns**: `V2CoverageResponse`
- **Error**: `ApiException<GetCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [403] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [404] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500Error([NotNullWhen(true)] out Error500Error? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoverageRequest` | `src/Oddsrelay/Requests/Service/GetCoverageRequest.cs` |
| `V2CoverageResponse` | `src/Oddsrelay/Models/AnyOf/V2CoverageResponse.cs` |
| `GetCoverageError` | `src/Oddsrelay/Errors/GetCoverageError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500Error` | `src/Oddsrelay/Models/Error500Error.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |

### GetHealth

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Health`
- **Error**: `ApiException<GetHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403([NotNullWhen(true)] out Error403? value)` [403] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500Error([NotNullWhen(true)] out Error500Error? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Health` | `src/Oddsrelay/Models/Health.cs` |
| `GetHealthError` | `src/Oddsrelay/Errors/GetHealthError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403` | `src/Oddsrelay/Models/Error403.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500Error` | `src/Oddsrelay/Models/Error500Error.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |

### GetLiveness

- **Signature**: `GetLiveness(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<GetLivenessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetString([NotNullWhen(true)] out string? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLivenessError` | `src/Oddsrelay/Errors/GetLivenessError.cs` |

### GetOpenApi

- **Signature**: `GetOpenApi(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GetOpenApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500Error([NotNullWhen(true)] out Error500Error? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenApiError` | `src/Oddsrelay/Errors/GetOpenApiError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500Error` | `src/Oddsrelay/Models/Error500Error.cs` |

### GetSpotlight

- **Signature**: `GetSpotlight(GetSpotlightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`
- **Returns**: `Spotlight`
- **Error**: `ApiException<GetSpotlightError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2Spotlight400ErrorGetSpotlight([NotNullWhen(true)] out V2Spotlight400ErrorGetSpotlight? value)` [400] · `TryGetError4042([NotNullWhen(true)] out Error4042? value)` [404] · `TryGetError4032([NotNullWhen(true)] out Error4032? value)` [429] · `TryGetError500Error([NotNullWhen(true)] out Error500Error? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpotlightRequest` | `src/Oddsrelay/Requests/Service/GetSpotlightRequest.cs` |
| `Spotlight` | `src/Oddsrelay/Models/Spotlight.cs` |
| `GetSpotlightError` | `src/Oddsrelay/Errors/GetSpotlightError.cs` |
| `V2Spotlight400ErrorGetSpotlight` | `src/Oddsrelay/Models/V2Spotlight400ErrorGetSpotlight.cs` |
| `Error4042` | `src/Oddsrelay/Models/Error4042.cs` |
| `Error4032` | `src/Oddsrelay/Models/Error4032.cs` |
| `Error500Error` | `src/Oddsrelay/Models/Error500Error.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |

### GetStatus

- **Signature**: `GetStatus(GetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`
- **Returns**: `Status2`
- **Error**: `ApiException<GetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError4292([NotNullWhen(true)] out Error4292? value)` [404] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500Error([NotNullWhen(true)] out Error500Error? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503([NotNullWhen(true)] out Error503? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatusRequest` | `src/Oddsrelay/Requests/Service/GetStatusRequest.cs` |
| `Status2` | `src/Oddsrelay/Models/Status2.cs` |
| `GetStatusError` | `src/Oddsrelay/Errors/GetStatusError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error4292` | `src/Oddsrelay/Models/Error4292.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500Error` | `src/Oddsrelay/Models/Error500Error.cs` |
| `Error503` | `src/Oddsrelay/Models/Error503.cs` |

