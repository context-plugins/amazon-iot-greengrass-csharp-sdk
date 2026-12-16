<!-- Generated file — do not edit; regenerated with the SDK. -->

# Greengrass — operations

Accessor: `client.Greengrass` · Source: `src/AmazonIotGreengrass/Api/Greengrass.cs` · 71 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateServiceRoleToAccount

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateServiceRoleToAccount(AssociateServiceRoleToAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AssociateServiceRoleToAccountResponse`
- **Result**: `Task<ApiResult<AssociateServiceRoleToAccountResponse, AssociateServiceRoleToAccountError>> AssociateServiceRoleToAccountAsResult(AssociateServiceRoleToAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateServiceRoleToAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateServiceRoleToAccountRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/AssociateServiceRoleToAccountRequest.cs` |
| `GreengrassServiceroleRequest` | `src/AmazonIotGreengrass/Models/GreengrassServiceroleRequest.cs` |
| `AssociateServiceRoleToAccountResponse` | `src/AmazonIotGreengrass/Models/AssociateServiceRoleToAccountResponse.cs` |
| `AssociateServiceRoleToAccountError` | `src/AmazonIotGreengrass/Errors/AssociateServiceRoleToAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### BatchAssociateClientDeviceWithCoreDevice

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateClientDeviceWithCoreDevice(BatchAssociateClientDeviceWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Returns**: `BatchAssociateClientDeviceWithCoreDeviceResponse`
- **Result**: `Task<ApiResult<BatchAssociateClientDeviceWithCoreDeviceResponse, BatchAssociateClientDeviceWithCoreDeviceError>> BatchAssociateClientDeviceWithCoreDeviceAsResult(BatchAssociateClientDeviceWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateClientDeviceWithCoreDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateClientDeviceWithCoreDeviceRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/BatchAssociateClientDeviceWithCoreDeviceRequest.cs` |
| `GreengrassV2CoreDevicesAssociateClientDevicesRequest` | `src/AmazonIotGreengrass/Models/GreengrassV2CoreDevicesAssociateClientDevicesRequest.cs` |
| `BatchAssociateClientDeviceWithCoreDeviceResponse` | `src/AmazonIotGreengrass/Models/BatchAssociateClientDeviceWithCoreDeviceResponse.cs` |
| `BatchAssociateClientDeviceWithCoreDeviceError` | `src/AmazonIotGreengrass/Errors/BatchAssociateClientDeviceWithCoreDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### BatchDisassociateClientDeviceFromCoreDevice

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateClientDeviceFromCoreDevice(BatchDisassociateClientDeviceFromCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Returns**: `BatchDisassociateClientDeviceFromCoreDeviceResponse`
- **Result**: `Task<ApiResult<BatchDisassociateClientDeviceFromCoreDeviceResponse, BatchDisassociateClientDeviceFromCoreDeviceError>> BatchDisassociateClientDeviceFromCoreDeviceAsResult(BatchDisassociateClientDeviceFromCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateClientDeviceFromCoreDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateClientDeviceFromCoreDeviceRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/BatchDisassociateClientDeviceFromCoreDeviceRequest.cs` |
| `GreengrassV2CoreDevicesDisassociateClientDevicesRequest` | `src/AmazonIotGreengrass/Models/GreengrassV2CoreDevicesDisassociateClientDevicesRequest.cs` |
| `BatchDisassociateClientDeviceFromCoreDeviceResponse` | `src/AmazonIotGreengrass/Models/BatchDisassociateClientDeviceFromCoreDeviceResponse.cs` |
| `BatchDisassociateClientDeviceFromCoreDeviceError` | `src/AmazonIotGreengrass/Errors/BatchDisassociateClientDeviceFromCoreDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### CancelDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `CancelDeployment(CancelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeploymentId`
- **Returns**: `CancelDeploymentResponse`
- **Result**: `Task<ApiResult<CancelDeploymentResponse, CancelDeploymentError>> CancelDeploymentAsResult(CancelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CancelDeploymentRequest.cs` |
| `CancelDeploymentResponse` | `src/AmazonIotGreengrass/Models/CancelDeploymentResponse.cs` |
| `CancelDeploymentError` | `src/AmazonIotGreengrass/Errors/CancelDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### CreateComponentVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateComponentVersion(CreateComponentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateComponentVersionResponse`
- **Result**: `Task<ApiResult<CreateComponentVersionResponse, CreateComponentVersionError>> CreateComponentVersionAsResult(CreateComponentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateComponentVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetRequestAlreadyInProgressException([NotNullWhen(true)] out RequestAlreadyInProgressException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateComponentVersionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateComponentVersionRequest.cs` |
| `GreengrassV2CreateComponentVersionRequest` | `src/AmazonIotGreengrass/Models/GreengrassV2CreateComponentVersionRequest.cs` |
| `CreateComponentVersionResponse` | `src/AmazonIotGreengrass/Models/CreateComponentVersionResponse.cs` |
| `CreateComponentVersionError` | `src/AmazonIotGreengrass/Errors/CreateComponentVersionError.cs` |
| `RequestAlreadyInProgressException` | `src/AmazonIotGreengrass/Models/RequestAlreadyInProgressException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonIotGreengrass/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### CreateConnectorDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnectorDefinition(CreateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectorDefinitionResponse`
- **Result**: `Task<ApiResult<CreateConnectorDefinitionResponse, CreateConnectorDefinitionError>> CreateConnectorDefinitionAsResult(CreateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateConnectorDefinitionRequest.cs` |
| `GreengrassDefinitionConnectorsRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionConnectorsRequest.cs` |
| `CreateConnectorDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateConnectorDefinitionResponse.cs` |
| `CreateConnectorDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateConnectorDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateCoreDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCoreDefinition(CreateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCoreDefinitionResponse`
- **Result**: `Task<ApiResult<CreateCoreDefinitionResponse, CreateCoreDefinitionError>> CreateCoreDefinitionAsResult(CreateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCoreDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCoreDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateCoreDefinitionRequest.cs` |
| `GreengrassDefinitionCoresRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionCoresRequest.cs` |
| `CreateCoreDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateCoreDefinitionResponse.cs` |
| `CreateCoreDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateCoreDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDeploymentResponse`
- **Result**: `Task<ApiResult<CreateDeploymentResponse, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetRequestAlreadyInProgressException([NotNullWhen(true)] out RequestAlreadyInProgressException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateDeploymentRequest.cs` |
| `GreengrassV2DeploymentsRequest` | `src/AmazonIotGreengrass/Models/GreengrassV2DeploymentsRequest.cs` |
| `CreateDeploymentResponse` | `src/AmazonIotGreengrass/Models/CreateDeploymentResponse.cs` |
| `CreateDeploymentError` | `src/AmazonIotGreengrass/Errors/CreateDeploymentError.cs` |
| `RequestAlreadyInProgressException` | `src/AmazonIotGreengrass/Models/RequestAlreadyInProgressException.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### CreateDeviceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeviceDefinition(CreateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDeviceDefinitionResponse`
- **Result**: `Task<ApiResult<CreateDeviceDefinitionResponse, CreateDeviceDefinitionError>> CreateDeviceDefinitionAsResult(CreateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeviceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeviceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateDeviceDefinitionRequest.cs` |
| `GreengrassDefinitionDevicesRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionDevicesRequest.cs` |
| `CreateDeviceDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateDeviceDefinitionResponse.cs` |
| `CreateDeviceDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateDeviceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateFunctionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFunctionDefinition(CreateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFunctionDefinitionResponse`
- **Result**: `Task<ApiResult<CreateFunctionDefinitionResponse, CreateFunctionDefinitionError>> CreateFunctionDefinitionAsResult(CreateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFunctionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFunctionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateFunctionDefinitionRequest.cs` |
| `GreengrassDefinitionFunctionsRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionFunctionsRequest.cs` |
| `CreateFunctionDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateFunctionDefinitionResponse.cs` |
| `CreateFunctionDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateFunctionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGroupResponse`
- **Result**: `Task<ApiResult<CreateGroupResponse, CreateGroupError>> CreateGroupAsResult(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateGroupRequest.cs` |
| `GreengrassGroupsRequest` | `src/AmazonIotGreengrass/Models/GreengrassGroupsRequest.cs` |
| `CreateGroupResponse` | `src/AmazonIotGreengrass/Models/CreateGroupResponse.cs` |
| `CreateGroupError` | `src/AmazonIotGreengrass/Errors/CreateGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateLoggerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLoggerDefinition(CreateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLoggerDefinitionResponse`
- **Result**: `Task<ApiResult<CreateLoggerDefinitionResponse, CreateLoggerDefinitionError>> CreateLoggerDefinitionAsResult(CreateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLoggerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLoggerDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateLoggerDefinitionRequest.cs` |
| `GreengrassDefinitionLoggersRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionLoggersRequest.cs` |
| `CreateLoggerDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateLoggerDefinitionResponse.cs` |
| `CreateLoggerDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateLoggerDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateResourceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateResourceDefinition(CreateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateResourceDefinitionResponse`
- **Result**: `Task<ApiResult<CreateResourceDefinitionResponse, CreateResourceDefinitionError>> CreateResourceDefinitionAsResult(CreateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResourceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResourceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateResourceDefinitionRequest.cs` |
| `GreengrassDefinitionResourcesRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionResourcesRequest.cs` |
| `CreateResourceDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateResourceDefinitionResponse.cs` |
| `CreateResourceDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateResourceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### CreateSoftwareUpdateJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSoftwareUpdateJob(CreateSoftwareUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSoftwareUpdateJobResponse`
- **Result**: `Task<ApiResult<CreateSoftwareUpdateJobResponse, CreateSoftwareUpdateJobError>> CreateSoftwareUpdateJobAsResult(CreateSoftwareUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSoftwareUpdateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSoftwareUpdateJobRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateSoftwareUpdateJobRequest.cs` |
| `GreengrassUpdatesRequest` | `src/AmazonIotGreengrass/Models/GreengrassUpdatesRequest.cs` |
| `CreateSoftwareUpdateJobResponse` | `src/AmazonIotGreengrass/Models/CreateSoftwareUpdateJobResponse.cs` |
| `CreateSoftwareUpdateJobError` | `src/AmazonIotGreengrass/Errors/CreateSoftwareUpdateJobError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### CreateSubscriptionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubscriptionDefinition(CreateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSubscriptionDefinitionResponse`
- **Result**: `Task<ApiResult<CreateSubscriptionDefinitionResponse, CreateSubscriptionDefinitionError>> CreateSubscriptionDefinitionAsResult(CreateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/CreateSubscriptionDefinitionRequest.cs` |
| `GreengrassDefinitionSubscriptionsRequest` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionSubscriptionsRequest.cs` |
| `CreateSubscriptionDefinitionResponse` | `src/AmazonIotGreengrass/Models/CreateSubscriptionDefinitionResponse.cs` |
| `CreateSubscriptionDefinitionError` | `src/AmazonIotGreengrass/Errors/CreateSubscriptionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteComponent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteComponent(DeleteComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteComponentError>> DeleteComponentAsResult(DeleteComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteComponentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteComponentRequest.cs` |
| `DeleteComponentError` | `src/AmazonIotGreengrass/Errors/DeleteComponentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### DeleteConnectorDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectorDefinition(DeleteConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteConnectorDefinitionError>> DeleteConnectorDefinitionAsResult(DeleteConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectorDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectorDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteConnectorDefinitionRequest.cs` |
| `DeleteConnectorDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteConnectorDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteCoreDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoreDefinition(DeleteCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCoreDefinitionError>> DeleteCoreDefinitionAsResult(DeleteCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCoreDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCoreDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteCoreDefinitionRequest.cs` |
| `DeleteCoreDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteCoreDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteCoreDevice

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCoreDevice(DeleteCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteCoreDeviceError>> DeleteCoreDeviceAsResult(DeleteCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCoreDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCoreDeviceRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteCoreDeviceRequest.cs` |
| `DeleteCoreDeviceError` | `src/AmazonIotGreengrass/Errors/DeleteCoreDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### DeleteDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeployment(DeleteDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeploymentId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteDeploymentError>> DeleteDeploymentAsResult(DeleteDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteDeploymentRequest.cs` |
| `DeleteDeploymentError` | `src/AmazonIotGreengrass/Errors/DeleteDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### DeleteDeviceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeviceDefinition(DeleteDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDeviceDefinitionError>> DeleteDeviceDefinitionAsResult(DeleteDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeviceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeviceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteDeviceDefinitionRequest.cs` |
| `DeleteDeviceDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteDeviceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteFunctionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFunctionDefinition(DeleteFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteFunctionDefinitionError>> DeleteFunctionDefinitionAsResult(DeleteFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFunctionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFunctionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteFunctionDefinitionRequest.cs` |
| `DeleteFunctionDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteFunctionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteGroupError>> DeleteGroupAsResult(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteGroupRequest.cs` |
| `DeleteGroupError` | `src/AmazonIotGreengrass/Errors/DeleteGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteLoggerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLoggerDefinition(DeleteLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLoggerDefinitionError>> DeleteLoggerDefinitionAsResult(DeleteLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLoggerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLoggerDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteLoggerDefinitionRequest.cs` |
| `DeleteLoggerDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteLoggerDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteResourceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourceDefinition(DeleteResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteResourceDefinitionError>> DeleteResourceDefinitionAsResult(DeleteResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteResourceDefinitionRequest.cs` |
| `DeleteResourceDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteResourceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DeleteSubscriptionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubscriptionDefinition(DeleteSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSubscriptionDefinitionError>> DeleteSubscriptionDefinitionAsResult(DeleteSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSubscriptionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DeleteSubscriptionDefinitionRequest.cs` |
| `DeleteSubscriptionDefinitionError` | `src/AmazonIotGreengrass/Errors/DeleteSubscriptionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### DescribeComponent

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComponent(DescribeComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `DescribeComponentResponse`
- **Result**: `Task<ApiResult<DescribeComponentResponse, DescribeComponentError>> DescribeComponentAsResult(DescribeComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComponentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/DescribeComponentRequest.cs` |
| `DescribeComponentResponse` | `src/AmazonIotGreengrass/Models/DescribeComponentResponse.cs` |
| `DescribeComponentError` | `src/AmazonIotGreengrass/Errors/DescribeComponentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### DisassociateServiceRoleFromAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateServiceRoleFromAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisassociateServiceRoleFromAccountResponse`
- **Result**: `Task<ApiResult<DisassociateServiceRoleFromAccountResponse, DisassociateServiceRoleFromAccountError>> DisassociateServiceRoleFromAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateServiceRoleFromAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateServiceRoleFromAccountResponse` | `src/AmazonIotGreengrass/Models/DisassociateServiceRoleFromAccountResponse.cs` |
| `DisassociateServiceRoleFromAccountError` | `src/AmazonIotGreengrass/Errors/DisassociateServiceRoleFromAccountError.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetComponent

- **Auth**: `options.Sigv4`
- **Signature**: `GetComponent(GetComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `recipeOutputFormat` ← `RecipeOutputFormat`
- **Returns**: `GetComponentResponse`
- **Result**: `Task<ApiResult<GetComponentResponse, GetComponentError>> GetComponentAsResult(GetComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComponentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetComponentRequest.cs` |
| `RecipeOutputFormatGetComponent` | `src/AmazonIotGreengrass/Models/Enums/RecipeOutputFormatGetComponent.cs` |
| `GetComponentResponse` | `src/AmazonIotGreengrass/Models/GetComponentResponse.cs` |
| `GetComponentError` | `src/AmazonIotGreengrass/Errors/GetComponentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetComponentVersionArtifact

- **Auth**: `options.Sigv4`
- **Signature**: `GetComponentVersionArtifact(GetComponentVersionArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`, `ArtifactName`
- **Query params (wire ← C#)**: `s3EndpointType` ← `S3EndpointType`
- **Returns**: `GetComponentVersionArtifactResponse`
- **Result**: `Task<ApiResult<GetComponentVersionArtifactResponse, GetComponentVersionArtifactError>> GetComponentVersionArtifactAsResult(GetComponentVersionArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetComponentVersionArtifactError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComponentVersionArtifactRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetComponentVersionArtifactRequest.cs` |
| `S3EndpointType` | `src/AmazonIotGreengrass/Models/Enums/S3EndpointType.cs` |
| `XAmzIotEndpointType` | `src/AmazonIotGreengrass/Models/Enums/XAmzIotEndpointType.cs` |
| `GetComponentVersionArtifactResponse` | `src/AmazonIotGreengrass/Models/GetComponentVersionArtifactResponse.cs` |
| `GetComponentVersionArtifactError` | `src/AmazonIotGreengrass/Errors/GetComponentVersionArtifactError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetConnectivityInfo

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectivityInfo(GetConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `GetConnectivityInfoResponse`
- **Result**: `Task<ApiResult<GetConnectivityInfoResponse, GetConnectivityInfoError>> GetConnectivityInfoAsResult(GetConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectivityInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectivityInfoRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetConnectivityInfoRequest.cs` |
| `GetConnectivityInfoResponse` | `src/AmazonIotGreengrass/Models/GetConnectivityInfoResponse.cs` |
| `GetConnectivityInfoError` | `src/AmazonIotGreengrass/Errors/GetConnectivityInfoError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetConnectivityInfo1

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectivityInfo1(GetConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `GreengrassGetConnectivityInfoResponse`
- **Result**: `Task<ApiResult<GreengrassGetConnectivityInfoResponse, GetConnectivityInfo1Error>> GetConnectivityInfo1AsResult(GetConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectivityInfo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectivityInfo1Request` | `src/AmazonIotGreengrass/Requests/Greengrass/GetConnectivityInfo1Request.cs` |
| `GreengrassGetConnectivityInfoResponse` | `src/AmazonIotGreengrass/Models/GreengrassGetConnectivityInfoResponse.cs` |
| `GetConnectivityInfo1Error` | `src/AmazonIotGreengrass/Errors/GetConnectivityInfo1Error.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### GetConnectorDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnectorDefinition(GetConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`
- **Returns**: `GetConnectorDefinitionResponse`
- **Result**: `Task<ApiResult<GetConnectorDefinitionResponse, GetConnectorDefinitionError>> GetConnectorDefinitionAsResult(GetConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConnectorDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectorDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetConnectorDefinitionRequest.cs` |
| `GetConnectorDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetConnectorDefinitionResponse.cs` |
| `GetConnectorDefinitionError` | `src/AmazonIotGreengrass/Errors/GetConnectorDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetCoreDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreDefinition(GetCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`
- **Returns**: `GetCoreDefinitionResponse`
- **Result**: `Task<ApiResult<GetCoreDefinitionResponse, GetCoreDefinitionError>> GetCoreDefinitionAsResult(GetCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetCoreDefinitionRequest.cs` |
| `GetCoreDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetCoreDefinitionResponse.cs` |
| `GetCoreDefinitionError` | `src/AmazonIotGreengrass/Errors/GetCoreDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetCoreDevice

- **Auth**: `options.Sigv4`
- **Signature**: `GetCoreDevice(GetCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Returns**: `GetCoreDeviceResponse`
- **Result**: `Task<ApiResult<GetCoreDeviceResponse, GetCoreDeviceError>> GetCoreDeviceAsResult(GetCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCoreDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoreDeviceRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetCoreDeviceRequest.cs` |
| `GetCoreDeviceResponse` | `src/AmazonIotGreengrass/Models/GetCoreDeviceResponse.cs` |
| `GetCoreDeviceError` | `src/AmazonIotGreengrass/Errors/GetCoreDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeploymentId`
- **Returns**: `GetDeploymentResponse`
- **Result**: `Task<ApiResult<GetDeploymentResponse, GetDeploymentError>> GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetDeploymentRequest.cs` |
| `GetDeploymentResponse` | `src/AmazonIotGreengrass/Models/GetDeploymentResponse.cs` |
| `GetDeploymentError` | `src/AmazonIotGreengrass/Errors/GetDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetDeviceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeviceDefinition(GetDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`
- **Returns**: `GetDeviceDefinitionResponse`
- **Result**: `Task<ApiResult<GetDeviceDefinitionResponse, GetDeviceDefinitionError>> GetDeviceDefinitionAsResult(GetDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeviceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeviceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetDeviceDefinitionRequest.cs` |
| `GetDeviceDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetDeviceDefinitionResponse.cs` |
| `GetDeviceDefinitionError` | `src/AmazonIotGreengrass/Errors/GetDeviceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetFunctionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetFunctionDefinition(GetFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`
- **Returns**: `GetFunctionDefinitionResponse`
- **Result**: `Task<ApiResult<GetFunctionDefinitionResponse, GetFunctionDefinitionError>> GetFunctionDefinitionAsResult(GetFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFunctionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFunctionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetFunctionDefinitionRequest.cs` |
| `GetFunctionDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetFunctionDefinitionResponse.cs` |
| `GetFunctionDefinitionError` | `src/AmazonIotGreengrass/Errors/GetFunctionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `GetGroupResponse`
- **Result**: `Task<ApiResult<GetGroupResponse, GetGroupError>> GetGroupAsResult(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetGroupRequest.cs` |
| `GetGroupResponse` | `src/AmazonIotGreengrass/Models/GetGroupResponse.cs` |
| `GetGroupError` | `src/AmazonIotGreengrass/Errors/GetGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetLoggerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetLoggerDefinition(GetLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`
- **Returns**: `GetLoggerDefinitionResponse`
- **Result**: `Task<ApiResult<GetLoggerDefinitionResponse, GetLoggerDefinitionError>> GetLoggerDefinitionAsResult(GetLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLoggerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggerDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetLoggerDefinitionRequest.cs` |
| `GetLoggerDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetLoggerDefinitionResponse.cs` |
| `GetLoggerDefinitionError` | `src/AmazonIotGreengrass/Errors/GetLoggerDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetResourceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceDefinition(GetResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`
- **Returns**: `GetResourceDefinitionResponse`
- **Result**: `Task<ApiResult<GetResourceDefinitionResponse, GetResourceDefinitionError>> GetResourceDefinitionAsResult(GetResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetResourceDefinitionRequest.cs` |
| `GetResourceDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetResourceDefinitionResponse.cs` |
| `GetResourceDefinitionError` | `src/AmazonIotGreengrass/Errors/GetResourceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### GetServiceRoleForAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceRoleForAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetServiceRoleForAccountResponse`
- **Result**: `Task<ApiResult<GetServiceRoleForAccountResponse, GetServiceRoleForAccountError>> GetServiceRoleForAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceRoleForAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceRoleForAccountResponse` | `src/AmazonIotGreengrass/Models/GetServiceRoleForAccountResponse.cs` |
| `GetServiceRoleForAccountError` | `src/AmazonIotGreengrass/Errors/GetServiceRoleForAccountError.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### GetSubscriptionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscriptionDefinition(GetSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`
- **Returns**: `GetSubscriptionDefinitionResponse`
- **Result**: `Task<ApiResult<GetSubscriptionDefinitionResponse, GetSubscriptionDefinitionError>> GetSubscriptionDefinitionAsResult(GetSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubscriptionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/GetSubscriptionDefinitionRequest.cs` |
| `GetSubscriptionDefinitionResponse` | `src/AmazonIotGreengrass/Models/GetSubscriptionDefinitionResponse.cs` |
| `GetSubscriptionDefinitionError` | `src/AmazonIotGreengrass/Errors/GetSubscriptionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListBulkDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListBulkDeployments(ListBulkDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListBulkDeploymentsResponse`
- **Result**: `Task<ApiResult<ListBulkDeploymentsResponse, ListBulkDeploymentsError>> ListBulkDeploymentsAsResult(ListBulkDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBulkDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBulkDeploymentsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListBulkDeploymentsRequest.cs` |
| `ListBulkDeploymentsResponse` | `src/AmazonIotGreengrass/Models/ListBulkDeploymentsResponse.cs` |
| `ListBulkDeploymentsError` | `src/AmazonIotGreengrass/Errors/ListBulkDeploymentsError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### ListClientDevicesAssociatedWithCoreDevice

- **Auth**: `options.Sigv4`
- **Signature**: `ListClientDevicesAssociatedWithCoreDevice(ListClientDevicesAssociatedWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListClientDevicesAssociatedWithCoreDeviceResponse`
- **Result**: `Task<ApiResult<ListClientDevicesAssociatedWithCoreDeviceResponse, ListClientDevicesAssociatedWithCoreDeviceError>> ListClientDevicesAssociatedWithCoreDeviceAsResult(ListClientDevicesAssociatedWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClientDevicesAssociatedWithCoreDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClientDevicesAssociatedWithCoreDeviceRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListClientDevicesAssociatedWithCoreDeviceRequest.cs` |
| `ListClientDevicesAssociatedWithCoreDeviceResponse` | `src/AmazonIotGreengrass/Models/ListClientDevicesAssociatedWithCoreDeviceResponse.cs` |
| `ListClientDevicesAssociatedWithCoreDeviceError` | `src/AmazonIotGreengrass/Errors/ListClientDevicesAssociatedWithCoreDeviceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListComponentVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListComponentVersions(ListComponentVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListComponentVersionsResponse`
- **Result**: `Task<ApiResult<ListComponentVersionsResponse, ListComponentVersionsError>> ListComponentVersionsAsResult(ListComponentVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComponentVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComponentVersionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListComponentVersionsRequest.cs` |
| `ListComponentVersionsResponse` | `src/AmazonIotGreengrass/Models/ListComponentVersionsResponse.cs` |
| `ListComponentVersionsError` | `src/AmazonIotGreengrass/Errors/ListComponentVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListComponents

- **Auth**: `options.Sigv4`
- **Signature**: `ListComponents(ListComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListComponentsResponse`
- **Result**: `Task<ApiResult<ListComponentsResponse, ListComponentsError>> ListComponentsAsResult(ListComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComponentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComponentsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListComponentsRequest.cs` |
| `Scope` | `src/AmazonIotGreengrass/Models/Enums/Scope.cs` |
| `ListComponentsResponse` | `src/AmazonIotGreengrass/Models/ListComponentsResponse.cs` |
| `ListComponentsError` | `src/AmazonIotGreengrass/Errors/ListComponentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListConnectorDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectorDefinitions(ListConnectorDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListConnectorDefinitionsResponse`
- **Result**: `Task<ApiResult<ListConnectorDefinitionsResponse, RawError>> ListConnectorDefinitionsAsResult(ListConnectorDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConnectorDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListConnectorDefinitionsRequest.cs` |
| `ListConnectorDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListConnectorDefinitionsResponse.cs` |

### ListCoreDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreDefinitions(ListCoreDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListCoreDefinitionsResponse`
- **Result**: `Task<ApiResult<ListCoreDefinitionsResponse, RawError>> ListCoreDefinitionsAsResult(ListCoreDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCoreDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListCoreDefinitionsRequest.cs` |
| `ListCoreDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListCoreDefinitionsResponse.cs` |

### ListCoreDevices

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoreDevices(ListCoreDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `thingGroupArn` ← `ThingGroupArn`, `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `runtime` ← `Runtime`
- **Returns**: `ListCoreDevicesResponse`
- **Result**: `Task<ApiResult<ListCoreDevicesResponse, ListCoreDevicesError>> ListCoreDevicesAsResult(ListCoreDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoreDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoreDevicesRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListCoreDevicesRequest.cs` |
| `StatusListCoreDevices` | `src/AmazonIotGreengrass/Models/Enums/StatusListCoreDevices.cs` |
| `ListCoreDevicesResponse` | `src/AmazonIotGreengrass/Models/ListCoreDevicesResponse.cs` |
| `ListCoreDevicesError` | `src/AmazonIotGreengrass/Errors/ListCoreDevicesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `targetArn` ← `TargetArn`, `historyFilter` ← `HistoryFilter`, `parentTargetArn` ← `ParentTargetArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDeploymentsResponse`
- **Result**: `Task<ApiResult<ListDeploymentsResponse, ListDeploymentsError>> ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListDeploymentsRequest.cs` |
| `HistoryFilter` | `src/AmazonIotGreengrass/Models/Enums/HistoryFilter.cs` |
| `ListDeploymentsResponse` | `src/AmazonIotGreengrass/Models/ListDeploymentsResponse.cs` |
| `ListDeploymentsError` | `src/AmazonIotGreengrass/Errors/ListDeploymentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListDeviceDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeviceDefinitions(ListDeviceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListDeviceDefinitionsResponse`
- **Result**: `Task<ApiResult<ListDeviceDefinitionsResponse, RawError>> ListDeviceDefinitionsAsResult(ListDeviceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDeviceDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListDeviceDefinitionsRequest.cs` |
| `ListDeviceDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListDeviceDefinitionsResponse.cs` |

### ListEffectiveDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListEffectiveDeployments(ListEffectiveDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEffectiveDeploymentsResponse`
- **Result**: `Task<ApiResult<ListEffectiveDeploymentsResponse, ListEffectiveDeploymentsError>> ListEffectiveDeploymentsAsResult(ListEffectiveDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEffectiveDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEffectiveDeploymentsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListEffectiveDeploymentsRequest.cs` |
| `ListEffectiveDeploymentsResponse` | `src/AmazonIotGreengrass/Models/ListEffectiveDeploymentsResponse.cs` |
| `ListEffectiveDeploymentsError` | `src/AmazonIotGreengrass/Errors/ListEffectiveDeploymentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListFunctionDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListFunctionDefinitions(ListFunctionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListFunctionDefinitionsResponse`
- **Result**: `Task<ApiResult<ListFunctionDefinitionsResponse, RawError>> ListFunctionDefinitionsAsResult(ListFunctionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFunctionDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListFunctionDefinitionsRequest.cs` |
| `ListFunctionDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListFunctionDefinitionsResponse.cs` |

### ListGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListGroupsResponse`
- **Result**: `Task<ApiResult<ListGroupsResponse, RawError>> ListGroupsAsResult(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListGroupsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListGroupsRequest.cs` |
| `ListGroupsResponse` | `src/AmazonIotGreengrass/Models/ListGroupsResponse.cs` |

### ListInstalledComponents

- **Auth**: `options.Sigv4`
- **Signature**: `ListInstalledComponents(ListInstalledComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDeviceThingName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `topologyFilter` ← `TopologyFilter`
- **Returns**: `ListInstalledComponentsResponse`
- **Result**: `Task<ApiResult<ListInstalledComponentsResponse, ListInstalledComponentsError>> ListInstalledComponentsAsResult(ListInstalledComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstalledComponentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstalledComponentsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListInstalledComponentsRequest.cs` |
| `TopologyFilter` | `src/AmazonIotGreengrass/Models/Enums/TopologyFilter.cs` |
| `ListInstalledComponentsResponse` | `src/AmazonIotGreengrass/Models/ListInstalledComponentsResponse.cs` |
| `ListInstalledComponentsError` | `src/AmazonIotGreengrass/Errors/ListInstalledComponentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListLoggerDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListLoggerDefinitions(ListLoggerDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListLoggerDefinitionsResponse`
- **Result**: `Task<ApiResult<ListLoggerDefinitionsResponse, RawError>> ListLoggerDefinitionsAsResult(ListLoggerDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListLoggerDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListLoggerDefinitionsRequest.cs` |
| `ListLoggerDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListLoggerDefinitionsResponse.cs` |

### ListResourceDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceDefinitions(ListResourceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListResourceDefinitionsResponse`
- **Result**: `Task<ApiResult<ListResourceDefinitionsResponse, RawError>> ListResourceDefinitionsAsResult(ListResourceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListResourceDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListResourceDefinitionsRequest.cs` |
| `ListResourceDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListResourceDefinitionsResponse.cs` |

### ListSubscriptionDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSubscriptionDefinitions(ListSubscriptionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListSubscriptionDefinitionsResponse`
- **Result**: `Task<ApiResult<ListSubscriptionDefinitionsResponse, RawError>> ListSubscriptionDefinitionsAsResult(ListSubscriptionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSubscriptionDefinitionsRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ListSubscriptionDefinitionsRequest.cs` |
| `ListSubscriptionDefinitionsResponse` | `src/AmazonIotGreengrass/Models/ListSubscriptionDefinitionsResponse.cs` |

### ResolveComponentCandidates

- **Auth**: `options.Sigv4`
- **Signature**: `ResolveComponentCandidates(ResolveComponentCandidatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ResolveComponentCandidatesResponse`
- **Result**: `Task<ApiResult<ResolveComponentCandidatesResponse, ResolveComponentCandidatesError>> ResolveComponentCandidatesAsResult(ResolveComponentCandidatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResolveComponentCandidatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveComponentCandidatesRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/ResolveComponentCandidatesRequest.cs` |
| `GreengrassV2ResolveComponentCandidatesRequest` | `src/AmazonIotGreengrass/Models/GreengrassV2ResolveComponentCandidatesRequest.cs` |
| `ResolveComponentCandidatesResponse` | `src/AmazonIotGreengrass/Models/ResolveComponentCandidatesResponse.cs` |
| `ResolveComponentCandidatesError` | `src/AmazonIotGreengrass/Errors/ResolveComponentCandidatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonIotGreengrass/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonIotGreengrass/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonIotGreengrass/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### StartBulkDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StartBulkDeployment(StartBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartBulkDeploymentResponse`
- **Result**: `Task<ApiResult<StartBulkDeploymentResponse, StartBulkDeploymentError>> StartBulkDeploymentAsResult(StartBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartBulkDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBulkDeploymentRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/StartBulkDeploymentRequest.cs` |
| `GreengrassBulkDeploymentsRequest` | `src/AmazonIotGreengrass/Models/GreengrassBulkDeploymentsRequest.cs` |
| `StartBulkDeploymentResponse` | `src/AmazonIotGreengrass/Models/StartBulkDeploymentResponse.cs` |
| `StartBulkDeploymentError` | `src/AmazonIotGreengrass/Errors/StartBulkDeploymentError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateConnectivityInfo

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectivityInfo(UpdateConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `UpdateConnectivityInfoResponse`
- **Result**: `Task<ApiResult<UpdateConnectivityInfoResponse, UpdateConnectivityInfoError>> UpdateConnectivityInfoAsResult(UpdateConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectivityInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectivityInfoRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectivityInfoRequest.cs` |
| `GreengrassThingsConnectivityInfoRequest` | `src/AmazonIotGreengrass/Models/GreengrassThingsConnectivityInfoRequest.cs` |
| `UpdateConnectivityInfoResponse` | `src/AmazonIotGreengrass/Models/UpdateConnectivityInfoResponse.cs` |
| `UpdateConnectivityInfoError` | `src/AmazonIotGreengrass/Errors/UpdateConnectivityInfoError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### UpdateConnectivityInfo1

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectivityInfo1(UpdateConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `GreengrassUpdateConnectivityInfoResponse`
- **Result**: `Task<ApiResult<GreengrassUpdateConnectivityInfoResponse, UpdateConnectivityInfo1Error>> UpdateConnectivityInfo1AsResult(UpdateConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectivityInfo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectivityInfo1Request` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectivityInfo1Request.cs` |
| `GreengrassThingsConnectivityInfoRequestUpdateConnectivityInfo` | `src/AmazonIotGreengrass/Models/GreengrassThingsConnectivityInfoRequestUpdateConnectivityInfo.cs` |
| `GreengrassUpdateConnectivityInfoResponse` | `src/AmazonIotGreengrass/Models/GreengrassUpdateConnectivityInfoResponse.cs` |
| `UpdateConnectivityInfo1Error` | `src/AmazonIotGreengrass/Errors/UpdateConnectivityInfo1Error.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### UpdateConnectorDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectorDefinition(UpdateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectorDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateConnectorDefinitionError>> UpdateConnectorDefinitionAsResult(UpdateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectorDefinitionRequest.cs` |
| `GreengrassDefinitionConnectorsRequestUpdateConnectorDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionConnectorsRequestUpdateConnectorDefinition.cs` |
| `UpdateConnectorDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateConnectorDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateCoreDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCoreDefinition(UpdateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CoreDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCoreDefinitionError>> UpdateCoreDefinitionAsResult(UpdateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCoreDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCoreDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateCoreDefinitionRequest.cs` |
| `GreengrassDefinitionCoresRequestUpdateCoreDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionCoresRequestUpdateCoreDefinition.cs` |
| `UpdateCoreDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateCoreDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateDeviceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDeviceDefinition(UpdateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeviceDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDeviceDefinitionError>> UpdateDeviceDefinitionAsResult(UpdateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDeviceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDeviceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateDeviceDefinitionRequest.cs` |
| `GreengrassDefinitionDevicesRequestUpdateDeviceDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionDevicesRequestUpdateDeviceDefinition.cs` |
| `UpdateDeviceDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateDeviceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateFunctionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFunctionDefinition(UpdateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FunctionDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateFunctionDefinitionError>> UpdateFunctionDefinitionAsResult(UpdateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFunctionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFunctionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateFunctionDefinitionRequest.cs` |
| `GreengrassDefinitionFunctionsRequestUpdateFunctionDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionFunctionsRequestUpdateFunctionDefinition.cs` |
| `UpdateFunctionDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateFunctionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateGroupError>> UpdateGroupAsResult(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateGroupRequest.cs` |
| `GreengrassGroupsRequestUpdateGroup` | `src/AmazonIotGreengrass/Models/GreengrassGroupsRequestUpdateGroup.cs` |
| `UpdateGroupError` | `src/AmazonIotGreengrass/Errors/UpdateGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateLoggerDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLoggerDefinition(UpdateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LoggerDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLoggerDefinitionError>> UpdateLoggerDefinitionAsResult(UpdateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLoggerDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLoggerDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateLoggerDefinitionRequest.cs` |
| `GreengrassDefinitionLoggersRequestUpdateLoggerDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionLoggersRequestUpdateLoggerDefinition.cs` |
| `UpdateLoggerDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateLoggerDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateResourceDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResourceDefinition(UpdateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourceDefinitionError>> UpdateResourceDefinitionAsResult(UpdateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResourceDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourceDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateResourceDefinitionRequest.cs` |
| `GreengrassDefinitionResourcesRequestUpdateResourceDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionResourcesRequestUpdateResourceDefinition.cs` |
| `UpdateResourceDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateResourceDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UpdateSubscriptionDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubscriptionDefinition(UpdateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionDefinitionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateSubscriptionDefinitionError>> UpdateSubscriptionDefinitionAsResult(UpdateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubscriptionDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionDefinitionRequest` | `src/AmazonIotGreengrass/Requests/Greengrass/UpdateSubscriptionDefinitionRequest.cs` |
| `GreengrassDefinitionSubscriptionsRequestUpdateSubscriptionDefinition` | `src/AmazonIotGreengrass/Models/GreengrassDefinitionSubscriptionsRequestUpdateSubscriptionDefinition.cs` |
| `UpdateSubscriptionDefinitionError` | `src/AmazonIotGreengrass/Errors/UpdateSubscriptionDefinitionError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

