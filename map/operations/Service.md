<!-- Generated file — do not edit; regenerated with the SDK. -->

# Service — operations

Accessor: `client.Service` · Source: `src/Oddsrelay/Api/Service.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCoverage

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader` OR anonymous
- **Signature**: `GetCoverage(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`
- **Returns**: `V2CoverageResponse`
- **Result**: `Task<ApiResult<V2CoverageResponse, GetCoverageError>> GetCoverageAsResult(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError404OddsRelayServiceApi([NotNullWhen(true)] out Error404OddsRelayServiceApi? value)` [404] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoverageRequest` | `src/Oddsrelay/Requests/Service/GetCoverageRequest.cs` |
| `V2CoverageResponse` | `src/Oddsrelay/Models/AnyOf/V2CoverageResponse.cs` |
| `GetCoverageError` | `src/Oddsrelay/Errors/GetCoverageError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error404OddsRelayServiceApi` | `src/Oddsrelay/Models/Error404OddsRelayServiceApi.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### GetHealth

- **Auth**: `options.BearerAuth` OR `options.ApiKeyHeader`
- **Signature**: `GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Health`
- **Result**: `Task<ApiResult<Health, GetHealthError>> GetHealthAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError401([NotNullWhen(true)] out Error401? value)` [401] · `TryGetError403OddsRelayDiscoveryApi([NotNullWhen(true)] out Error403OddsRelayDiscoveryApi? value)` [403] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Health` | `src/Oddsrelay/Models/Health.cs` |
| `GetHealthError` | `src/Oddsrelay/Errors/GetHealthError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error401` | `src/Oddsrelay/Models/Error401.cs` |
| `Error403OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error403OddsRelayDiscoveryApi.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

### GetLiveness

- **Signature**: `GetLiveness(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, GetLivenessError>> GetLivenessAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLivenessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetString([NotNullWhen(true)] out string? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLivenessError` | `src/Oddsrelay/Errors/GetLivenessError.cs` |

### GetOpenApi

- **Signature**: `GetOpenApi(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, GetOpenApiError>> GetOpenApiAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOpenApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenApiError` | `src/Oddsrelay/Errors/GetOpenApiError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |

### GetStatus

- **Signature**: `GetStatus(GetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `region` ← `Region`
- **Returns**: `StatusOddsRelayServiceApi`
- **Result**: `Task<ApiResult<StatusOddsRelayServiceApi, GetStatusError>> GetStatusAsResult(GetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetError400([NotNullWhen(true)] out Error400? value)` [400] · `TryGetError404OddsRelayServiceApi([NotNullWhen(true)] out Error404OddsRelayServiceApi? value)` [404] · `TryGetError429([NotNullWhen(true)] out Error429? value)` [429] · `TryGetError500([NotNullWhen(true)] out Error500? value)` [500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [502] · `TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatusRequest` | `src/Oddsrelay/Requests/Service/GetStatusRequest.cs` |
| `StatusOddsRelayServiceApi` | `src/Oddsrelay/Models/StatusOddsRelayServiceApi.cs` |
| `GetStatusError` | `src/Oddsrelay/Errors/GetStatusError.cs` |
| `Error400` | `src/Oddsrelay/Models/Error400.cs` |
| `Error404OddsRelayServiceApi` | `src/Oddsrelay/Models/Error404OddsRelayServiceApi.cs` |
| `Error429` | `src/Oddsrelay/Models/Error429.cs` |
| `Error500` | `src/Oddsrelay/Models/Error500.cs` |
| `Error503OddsRelayDiscoveryApi` | `src/Oddsrelay/Models/Error503OddsRelayDiscoveryApi.cs` |

