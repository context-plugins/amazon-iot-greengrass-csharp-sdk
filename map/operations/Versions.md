<!-- Generated file — do not edit; regenerated with the SDK. -->

# Versions — operations

Accessor: `client.Versions` · Source: `src/AmazonIotGreengrass/Api/Versions.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnectorDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnectorDefinitionVersion(CreateConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`
- **Returns**: `CreateConnectorDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateConnectorDefinitionVersionResponse, CreateConnectorDefinitionVersionError>> CreateConnectorDefinitionVersionAsResult(CreateConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateConnectorDefinitionVersionRequest.cs` |
| `ConnectorDefinitionVersion` | `src/AmazonIotGreengrass/Models/ConnectorDefinitionVersion.cs` |
| `CreateConnectorDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateConnectorDefinitionVersionResponse.cs` |
| `CreateConnectorDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateConnectorDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateCoreDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCoreDefinitionVersion(CreateCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`
- **Returns**: `CreateCoreDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateCoreDefinitionVersionResponse, CreateCoreDefinitionVersionError>> CreateCoreDefinitionVersionAsResult(CreateCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCoreDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCoreDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateCoreDefinitionVersionRequest.cs` |
| `CoreDefinitionVersion` | `src/AmazonIotGreengrass/Models/CoreDefinitionVersion.cs` |
| `CreateCoreDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateCoreDefinitionVersionResponse.cs` |
| `CreateCoreDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateCoreDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateDeviceDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeviceDefinitionVersion(CreateDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`
- **Returns**: `CreateDeviceDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateDeviceDefinitionVersionResponse, CreateDeviceDefinitionVersionError>> CreateDeviceDefinitionVersionAsResult(CreateDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeviceDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeviceDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateDeviceDefinitionVersionRequest.cs` |
| `DeviceDefinitionVersion` | `src/AmazonIotGreengrass/Models/DeviceDefinitionVersion.cs` |
| `CreateDeviceDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateDeviceDefinitionVersionResponse.cs` |
| `CreateDeviceDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateDeviceDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateFunctionDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFunctionDefinitionVersion(CreateFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`
- **Returns**: `CreateFunctionDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateFunctionDefinitionVersionResponse, CreateFunctionDefinitionVersionError>> CreateFunctionDefinitionVersionAsResult(CreateFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFunctionDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFunctionDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateFunctionDefinitionVersionRequest.cs` |
| `FunctionDefinitionVersion` | `src/AmazonIotGreengrass/Models/FunctionDefinitionVersion.cs` |
| `CreateFunctionDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateFunctionDefinitionVersionResponse.cs` |
| `CreateFunctionDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateFunctionDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateGroupVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroupVersion(CreateGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `CreateGroupVersionResponse`
- **Result**: `Task<ApiResult<CreateGroupVersionResponse, CreateGroupVersionError>> CreateGroupVersionAsResult(CreateGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGroupVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateGroupVersionRequest.cs` |
| `GroupVersion` | `src/AmazonIotGreengrass/Models/GroupVersion.cs` |
| `CreateGroupVersionResponse` | `src/AmazonIotGreengrass/Models/CreateGroupVersionResponse.cs` |
| `CreateGroupVersionError` | `src/AmazonIotGreengrass/Errors/CreateGroupVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateLoggerDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoggerDefinitionVersion(CreateLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`
- **Returns**: `CreateLoggerDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateLoggerDefinitionVersionResponse, CreateLoggerDefinitionVersionError>> CreateLoggerDefinitionVersionAsResult(CreateLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLoggerDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoggerDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateLoggerDefinitionVersionRequest.cs` |
| `LoggerDefinitionVersion` | `src/AmazonIotGreengrass/Models/LoggerDefinitionVersion.cs` |
| `CreateLoggerDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateLoggerDefinitionVersionResponse.cs` |
| `CreateLoggerDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateLoggerDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateResourceDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateResourceDefinitionVersion(CreateResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`
- **Returns**: `CreateResourceDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateResourceDefinitionVersionResponse, CreateResourceDefinitionVersionError>> CreateResourceDefinitionVersionAsResult(CreateResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResourceDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResourceDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateResourceDefinitionVersionRequest.cs` |
| `ResourceDefinitionVersion` | `src/AmazonIotGreengrass/Models/ResourceDefinitionVersion.cs` |
| `CreateResourceDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateResourceDefinitionVersionResponse.cs` |
| `CreateResourceDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateResourceDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateSubscriptionDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionDefinitionVersion(CreateSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`
- **Returns**: `CreateSubscriptionDefinitionVersionResponse`
- **Result**: `Task<ApiResult<CreateSubscriptionDefinitionVersionResponse, CreateSubscriptionDefinitionVersionError>> CreateSubscriptionDefinitionVersionAsResult(CreateSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/CreateSubscriptionDefinitionVersionRequest.cs` |
| `SubscriptionDefinitionVersion` | `src/AmazonIotGreengrass/Models/SubscriptionDefinitionVersion.cs` |
| `CreateSubscriptionDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/CreateSubscriptionDefinitionVersionResponse.cs` |
| `CreateSubscriptionDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/CreateSubscriptionDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetConnectorDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectorDefinitionVersion(GetConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`, `ConnectorDefinitionVersionId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`
- **Returns**: `GetConnectorDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetConnectorDefinitionVersionResponse, GetConnectorDefinitionVersionError>> GetConnectorDefinitionVersionAsResult(GetConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectorDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectorDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetConnectorDefinitionVersionRequest.cs` |
| `GetConnectorDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetConnectorDefinitionVersionResponse.cs` |
| `GetConnectorDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetConnectorDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetCoreDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreDefinitionVersion(GetCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`, `CoreDefinitionVersionId`
- **Returns**: `GetCoreDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetCoreDefinitionVersionResponse, GetCoreDefinitionVersionError>> GetCoreDefinitionVersionAsResult(GetCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetCoreDefinitionVersionRequest.cs` |
| `GetCoreDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetCoreDefinitionVersionResponse.cs` |
| `GetCoreDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetCoreDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetDeviceDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeviceDefinitionVersion(GetDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`, `DeviceDefinitionVersionId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`
- **Returns**: `GetDeviceDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetDeviceDefinitionVersionResponse, GetDeviceDefinitionVersionError>> GetDeviceDefinitionVersionAsResult(GetDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeviceDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeviceDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetDeviceDefinitionVersionRequest.cs` |
| `GetDeviceDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetDeviceDefinitionVersionResponse.cs` |
| `GetDeviceDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetDeviceDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetFunctionDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetFunctionDefinitionVersion(GetFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`, `FunctionDefinitionVersionId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`
- **Returns**: `GetFunctionDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetFunctionDefinitionVersionResponse, GetFunctionDefinitionVersionError>> GetFunctionDefinitionVersionAsResult(GetFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFunctionDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFunctionDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetFunctionDefinitionVersionRequest.cs` |
| `GetFunctionDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetFunctionDefinitionVersionResponse.cs` |
| `GetFunctionDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetFunctionDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetGroupVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupVersion(GetGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`, `GroupVersionId`
- **Returns**: `GetGroupVersionResponse`
- **Result**: `Task<ApiResult<GetGroupVersionResponse, GetGroupVersionError>> GetGroupVersionAsResult(GetGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetGroupVersionRequest.cs` |
| `GetGroupVersionResponse` | `src/AmazonIotGreengrass/Models/GetGroupVersionResponse.cs` |
| `GetGroupVersionError` | `src/AmazonIotGreengrass/Errors/GetGroupVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetLoggerDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetLoggerDefinitionVersion(GetLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`, `LoggerDefinitionVersionId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`
- **Returns**: `GetLoggerDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetLoggerDefinitionVersionResponse, GetLoggerDefinitionVersionError>> GetLoggerDefinitionVersionAsResult(GetLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLoggerDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggerDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetLoggerDefinitionVersionRequest.cs` |
| `GetLoggerDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetLoggerDefinitionVersionResponse.cs` |
| `GetLoggerDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetLoggerDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetResourceDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceDefinitionVersion(GetResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`, `ResourceDefinitionVersionId`
- **Returns**: `GetResourceDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetResourceDefinitionVersionResponse, GetResourceDefinitionVersionError>> GetResourceDefinitionVersionAsResult(GetResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetResourceDefinitionVersionRequest.cs` |
| `GetResourceDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetResourceDefinitionVersionResponse.cs` |
| `GetResourceDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetResourceDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetSubscriptionDefinitionVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscriptionDefinitionVersion(GetSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`, `SubscriptionDefinitionVersionId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`
- **Returns**: `GetSubscriptionDefinitionVersionResponse`
- **Result**: `Task<ApiResult<GetSubscriptionDefinitionVersionResponse, GetSubscriptionDefinitionVersionError>> GetSubscriptionDefinitionVersionAsResult(GetSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubscriptionDefinitionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionDefinitionVersionRequest` | `src/AmazonIotGreengrass/Requests/Versions/GetSubscriptionDefinitionVersionRequest.cs` |
| `GetSubscriptionDefinitionVersionResponse` | `src/AmazonIotGreengrass/Models/GetSubscriptionDefinitionVersionResponse.cs` |
| `GetSubscriptionDefinitionVersionError` | `src/AmazonIotGreengrass/Errors/GetSubscriptionDefinitionVersionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListComponentVersions2

- **Auth**: `options.Sigv4`
- **Signature**: `ListComponentVersions2(ListComponentVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListComponentVersionsResponse`
- **Result**: `Task<ApiResult<ListComponentVersionsResponse, ListComponentVersions2Error>> ListComponentVersions2AsResult(ListComponentVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComponentVersions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComponentVersions2Request` | `src/AmazonIotGreengrass/Requests/Versions/ListComponentVersions2Request.cs` |
| `ListComponentVersionsResponse` | `src/AmazonIotGreengrass/Models/ListComponentVersionsResponse.cs` |
| `ListComponentVersions2Error` | `src/AmazonIotGreengrass/Errors/ListComponentVersions2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListConnectorDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectorDefinitionVersions(ListConnectorDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListConnectorDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListConnectorDefinitionVersionsResponse, ListConnectorDefinitionVersionsError>> ListConnectorDefinitionVersionsAsResult(ListConnectorDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListConnectorDefinitionVersionsRequest.cs` |
| `ListConnectorDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListConnectorDefinitionVersionsResponse.cs` |
| `ListConnectorDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListConnectorDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListCoreDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreDefinitionVersions(ListCoreDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListCoreDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListCoreDefinitionVersionsResponse, ListCoreDefinitionVersionsError>> ListCoreDefinitionVersionsAsResult(ListCoreDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListCoreDefinitionVersionsRequest.cs` |
| `ListCoreDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListCoreDefinitionVersionsResponse.cs` |
| `ListCoreDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListCoreDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListDeviceDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeviceDefinitionVersions(ListDeviceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListDeviceDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListDeviceDefinitionVersionsResponse, ListDeviceDefinitionVersionsError>> ListDeviceDefinitionVersionsAsResult(ListDeviceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeviceDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeviceDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListDeviceDefinitionVersionsRequest.cs` |
| `ListDeviceDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListDeviceDefinitionVersionsResponse.cs` |
| `ListDeviceDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListDeviceDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListFunctionDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListFunctionDefinitionVersions(ListFunctionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListFunctionDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListFunctionDefinitionVersionsResponse, ListFunctionDefinitionVersionsError>> ListFunctionDefinitionVersionsAsResult(ListFunctionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFunctionDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFunctionDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListFunctionDefinitionVersionsRequest.cs` |
| `ListFunctionDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListFunctionDefinitionVersionsResponse.cs` |
| `ListFunctionDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListFunctionDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListGroupVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupVersions(ListGroupVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListGroupVersionsResponse`
- **Result**: `Task<ApiResult<ListGroupVersionsResponse, ListGroupVersionsError>> ListGroupVersionsAsResult(ListGroupVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListGroupVersionsRequest.cs` |
| `ListGroupVersionsResponse` | `src/AmazonIotGreengrass/Models/ListGroupVersionsResponse.cs` |
| `ListGroupVersionsError` | `src/AmazonIotGreengrass/Errors/ListGroupVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListLoggerDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListLoggerDefinitionVersions(ListLoggerDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListLoggerDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListLoggerDefinitionVersionsResponse, ListLoggerDefinitionVersionsError>> ListLoggerDefinitionVersionsAsResult(ListLoggerDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLoggerDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLoggerDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListLoggerDefinitionVersionsRequest.cs` |
| `ListLoggerDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListLoggerDefinitionVersionsResponse.cs` |
| `ListLoggerDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListLoggerDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListResourceDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceDefinitionVersions(ListResourceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListResourceDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListResourceDefinitionVersionsResponse, ListResourceDefinitionVersionsError>> ListResourceDefinitionVersionsAsResult(ListResourceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResourceDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListResourceDefinitionVersionsRequest.cs` |
| `ListResourceDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListResourceDefinitionVersionsResponse.cs` |
| `ListResourceDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListResourceDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListSubscriptionDefinitionVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionDefinitionVersions(ListSubscriptionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListSubscriptionDefinitionVersionsResponse`
- **Result**: `Task<ApiResult<ListSubscriptionDefinitionVersionsResponse, ListSubscriptionDefinitionVersionsError>> ListSubscriptionDefinitionVersionsAsResult(ListSubscriptionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSubscriptionDefinitionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSubscriptionDefinitionVersionsRequest` | `src/AmazonIotGreengrass/Requests/Versions/ListSubscriptionDefinitionVersionsRequest.cs` |
| `ListSubscriptionDefinitionVersionsResponse` | `src/AmazonIotGreengrass/Models/ListSubscriptionDefinitionVersionsResponse.cs` |
| `ListSubscriptionDefinitionVersionsError` | `src/AmazonIotGreengrass/Errors/ListSubscriptionDefinitionVersionsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

