<!-- Generated file — do not edit; regenerated with the SDK. -->

# Role — operations

Accessor: `client.Role` · Source: `src/AmazonIotGreengrass/Api/Role.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateRoleToGroup

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateRoleToGroup(AssociateRoleToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `AssociateRoleToGroupResponse`
- **Result**: `Task<ApiResult<AssociateRoleToGroupResponse, AssociateRoleToGroupError>> AssociateRoleToGroupAsResult(AssociateRoleToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateRoleToGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateRoleToGroupRequest` | `src/AmazonIotGreengrass/Requests/Role/AssociateRoleToGroupRequest.cs` |
| `GreengrassGroupsRoleRequest` | `src/AmazonIotGreengrass/Models/GreengrassGroupsRoleRequest.cs` |
| `AssociateRoleToGroupResponse` | `src/AmazonIotGreengrass/Models/AssociateRoleToGroupResponse.cs` |
| `AssociateRoleToGroupError` | `src/AmazonIotGreengrass/Errors/AssociateRoleToGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### DisassociateRoleFromGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateRoleFromGroup(DisassociateRoleFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `DisassociateRoleFromGroupResponse`
- **Result**: `Task<ApiResult<DisassociateRoleFromGroupResponse, DisassociateRoleFromGroupError>> DisassociateRoleFromGroupAsResult(DisassociateRoleFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateRoleFromGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateRoleFromGroupRequest` | `src/AmazonIotGreengrass/Requests/Role/DisassociateRoleFromGroupRequest.cs` |
| `DisassociateRoleFromGroupResponse` | `src/AmazonIotGreengrass/Models/DisassociateRoleFromGroupResponse.cs` |
| `DisassociateRoleFromGroupError` | `src/AmazonIotGreengrass/Errors/DisassociateRoleFromGroupError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

### GetAssociatedRole

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssociatedRole(GetAssociatedRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `GetAssociatedRoleResponse`
- **Result**: `Task<ApiResult<GetAssociatedRoleResponse, GetAssociatedRoleError>> GetAssociatedRoleAsResult(GetAssociatedRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssociatedRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssociatedRoleRequest` | `src/AmazonIotGreengrass/Requests/Role/GetAssociatedRoleRequest.cs` |
| `GetAssociatedRoleResponse` | `src/AmazonIotGreengrass/Models/GetAssociatedRoleResponse.cs` |
| `GetAssociatedRoleError` | `src/AmazonIotGreengrass/Errors/GetAssociatedRoleError.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |
| `InternalServerErrorException` | `src/AmazonIotGreengrass/Models/InternalServerErrorException.cs` |

