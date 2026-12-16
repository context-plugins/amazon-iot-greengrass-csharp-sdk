<!-- Generated file — do not edit; regenerated with the SDK. -->

# Certificateauthorities — operations

Accessor: `client.Certificateauthorities` · Source: `src/AmazonIotGreengrass/Api/Certificateauthorities.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroupCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroupCertificateAuthority(CreateGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `CreateGroupCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<CreateGroupCertificateAuthorityResponse, CreateGroupCertificateAuthorityError>> CreateGroupCertificateAuthorityAsResult(CreateGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGroupCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupCertificateAuthorityRequest` | `src/AmazonIotGreengrass/Requests/Certificateauthorities/CreateGroupCertificateAuthorityRequest.cs` |
| `CreateGroupCertificateAuthorityResponse` | `src/AmazonIotGreengrass/Models/CreateGroupCertificateAuthorityResponse.cs` |
| `CreateGroupCertificateAuthorityError` | `src/AmazonIotGreengrass/Errors/CreateGroupCertificateAuthorityError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### GetGroupCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupCertificateAuthority(GetGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateAuthorityId`, `GroupId`
- **Returns**: `GetGroupCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<GetGroupCertificateAuthorityResponse, GetGroupCertificateAuthorityError>> GetGroupCertificateAuthorityAsResult(GetGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupCertificateAuthorityRequest` | `src/AmazonIotGreengrass/Requests/Certificateauthorities/GetGroupCertificateAuthorityRequest.cs` |
| `GetGroupCertificateAuthorityResponse` | `src/AmazonIotGreengrass/Models/GetGroupCertificateAuthorityResponse.cs` |
| `GetGroupCertificateAuthorityError` | `src/AmazonIotGreengrass/Errors/GetGroupCertificateAuthorityError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### GetGroupCertificateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetGroupCertificateConfiguration(GetGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `GetGroupCertificateConfigurationResponse`
- **Result**: `Task<ApiResult<GetGroupCertificateConfigurationResponse, GetGroupCertificateConfigurationError>> GetGroupCertificateConfigurationAsResult(GetGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupCertificateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupCertificateConfigurationRequest` | `src/AmazonIotGreengrass/Requests/Certificateauthorities/GetGroupCertificateConfigurationRequest.cs` |
| `GetGroupCertificateConfigurationResponse` | `src/AmazonIotGreengrass/Models/GetGroupCertificateConfigurationResponse.cs` |
| `GetGroupCertificateConfigurationError` | `src/AmazonIotGreengrass/Errors/GetGroupCertificateConfigurationError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### ListGroupCertificateAuthorities

- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupCertificateAuthorities(ListGroupCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ListGroupCertificateAuthoritiesResponse`
- **Result**: `Task<ApiResult<ListGroupCertificateAuthoritiesResponse, ListGroupCertificateAuthoritiesError>> ListGroupCertificateAuthoritiesAsResult(ListGroupCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupCertificateAuthoritiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupCertificateAuthoritiesRequest` | `src/AmazonIotGreengrass/Requests/Certificateauthorities/ListGroupCertificateAuthoritiesRequest.cs` |
| `ListGroupCertificateAuthoritiesResponse` | `src/AmazonIotGreengrass/Models/ListGroupCertificateAuthoritiesResponse.cs` |
| `ListGroupCertificateAuthoritiesError` | `src/AmazonIotGreengrass/Errors/ListGroupCertificateAuthoritiesError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### UpdateGroupCertificateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroupCertificateConfiguration(UpdateGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `UpdateGroupCertificateConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateGroupCertificateConfigurationResponse, UpdateGroupCertificateConfigurationError>> UpdateGroupCertificateConfigurationAsResult(UpdateGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGroupCertificateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupCertificateConfigurationRequest` | `src/AmazonIotGreengrass/Requests/Certificateauthorities/UpdateGroupCertificateConfigurationRequest.cs` |
| `GreengrassGroupsCertificateauthoritiesConfigurationExpiryRequest` | `src/AmazonIotGreengrass/Models/GreengrassGroupsCertificateauthoritiesConfigurationExpiryRequest.cs` |
| `UpdateGroupCertificateConfigurationResponse` | `src/AmazonIotGreengrass/Models/UpdateGroupCertificateConfigurationResponse.cs` |
| `UpdateGroupCertificateConfigurationError` | `src/AmazonIotGreengrass/Errors/UpdateGroupCertificateConfigurationError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

