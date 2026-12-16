<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonIotGreengrass/Api/Operations.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBulkDeploymentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetBulkDeploymentStatus(GetBulkDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BulkDeploymentId`
- **Returns**: `GetBulkDeploymentStatusResponse`
- **Result**: `Task<ApiResult<GetBulkDeploymentStatusResponse, GetBulkDeploymentStatusError>> GetBulkDeploymentStatusAsResult(GetBulkDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBulkDeploymentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBulkDeploymentStatusRequest` | `src/AmazonIotGreengrass/Requests/Operations/GetBulkDeploymentStatusRequest.cs` |
| `GetBulkDeploymentStatusResponse` | `src/AmazonIotGreengrass/Models/GetBulkDeploymentStatusResponse.cs` |
| `GetBulkDeploymentStatusError` | `src/AmazonIotGreengrass/Errors/GetBulkDeploymentStatusError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetDeploymentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeploymentStatus(GetDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeploymentId`, `GroupId`
- **Returns**: `GetDeploymentStatusResponse`
- **Result**: `Task<ApiResult<GetDeploymentStatusResponse, GetDeploymentStatusError>> GetDeploymentStatusAsResult(GetDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentStatusRequest` | `src/AmazonIotGreengrass/Requests/Operations/GetDeploymentStatusRequest.cs` |
| `GetDeploymentStatusResponse` | `src/AmazonIotGreengrass/Models/GetDeploymentStatusResponse.cs` |
| `GetDeploymentStatusError` | `src/AmazonIotGreengrass/Errors/GetDeploymentStatusError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetThingRuntimeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetThingRuntimeConfiguration(GetThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `GetThingRuntimeConfigurationResponse`
- **Result**: `Task<ApiResult<GetThingRuntimeConfigurationResponse, GetThingRuntimeConfigurationError>> GetThingRuntimeConfigurationAsResult(GetThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThingRuntimeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThingRuntimeConfigurationRequest` | `src/AmazonIotGreengrass/Requests/Operations/GetThingRuntimeConfigurationRequest.cs` |
| `GetThingRuntimeConfigurationResponse` | `src/AmazonIotGreengrass/Models/GetThingRuntimeConfigurationResponse.cs` |
| `GetThingRuntimeConfigurationError` | `src/AmazonIotGreengrass/Errors/GetThingRuntimeConfigurationError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### ListBulkDeploymentDetailedReports

- **Auth**: `options.Sigv4`
- **Signature**: `ListBulkDeploymentDetailedReports(ListBulkDeploymentDetailedReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BulkDeploymentId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListBulkDeploymentDetailedReportsResponse`
- **Result**: `Task<ApiResult<ListBulkDeploymentDetailedReportsResponse, ListBulkDeploymentDetailedReportsError>> ListBulkDeploymentDetailedReportsAsResult(ListBulkDeploymentDetailedReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBulkDeploymentDetailedReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBulkDeploymentDetailedReportsRequest` | `src/AmazonIotGreengrass/Requests/Operations/ListBulkDeploymentDetailedReportsRequest.cs` |
| `ListBulkDeploymentDetailedReportsResponse` | `src/AmazonIotGreengrass/Models/ListBulkDeploymentDetailedReportsResponse.cs` |
| `ListBulkDeploymentDetailedReportsError` | `src/AmazonIotGreengrass/Errors/ListBulkDeploymentDetailedReportsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ResetDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ResetDeployments(ResetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ResetDeploymentsResponse`
- **Result**: `Task<ApiResult<ResetDeploymentsResponse, ResetDeploymentsError>> ResetDeploymentsAsResult(ResetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetDeploymentsRequest` | `src/AmazonIotGreengrass/Requests/Operations/ResetDeploymentsRequest.cs` |
| `GreengrassGroupsDeploymentsResetRequest` | `src/AmazonIotGreengrass/Models/GreengrassGroupsDeploymentsResetRequest.cs` |
| `ResetDeploymentsResponse` | `src/AmazonIotGreengrass/Models/ResetDeploymentsResponse.cs` |
| `ResetDeploymentsError` | `src/AmazonIotGreengrass/Errors/ResetDeploymentsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### StopBulkDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StopBulkDeployment(StopBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BulkDeploymentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopBulkDeploymentError>> StopBulkDeploymentAsResult(StopBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopBulkDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopBulkDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Operations/StopBulkDeploymentRequest.cs` |
| `StopBulkDeploymentError` | `src/AmazonIotGreengrass/Errors/StopBulkDeploymentError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateThingRuntimeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateThingRuntimeConfiguration(UpdateThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingRuntimeConfigurationError>> UpdateThingRuntimeConfigurationAsResult(UpdateThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateThingRuntimeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingRuntimeConfigurationRequest` | `src/AmazonIotGreengrass/Requests/Operations/UpdateThingRuntimeConfigurationRequest.cs` |
| `GreengrassThingsRuntimeconfigRequest` | `src/AmazonIotGreengrass/Models/GreengrassThingsRuntimeconfigRequest.cs` |
| `UpdateThingRuntimeConfigurationError` | `src/AmazonIotGreengrass/Errors/UpdateThingRuntimeConfigurationError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

