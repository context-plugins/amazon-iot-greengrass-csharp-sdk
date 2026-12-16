<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonIotGreengrass/Api/Tags.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonIotGreengrass/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonIotGreengrass/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonIotGreengrass/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### ListTagsForResource1

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `GreengrassListTagsForResourceResponse`
- **Result**: `Task<ApiResult<GreengrassListTagsForResourceResponse, ListTagsForResource1Error>> ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource1Request` | `src/AmazonIotGreengrass/Requests/Tags/ListTagsForResource1Request.cs` |
| `GreengrassListTagsForResourceResponse` | `src/AmazonIotGreengrass/Models/GreengrassListTagsForResourceResponse.cs` |
| `ListTagsForResource1Error` | `src/AmazonIotGreengrass/Errors/ListTagsForResource1Error.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonIotGreengrass/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonIotGreengrass/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonIotGreengrass/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### TagResource1

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResource1Error>> TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource1Request` | `src/AmazonIotGreengrass/Requests/Tags/TagResource1Request.cs` |
| `GreengrassListTagsForResourceResponse` | `src/AmazonIotGreengrass/Models/GreengrassListTagsForResourceResponse.cs` |
| `TagResource1Error` | `src/AmazonIotGreengrass/Errors/TagResource1Error.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonIotGreengrass/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonIotGreengrass/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonIotGreengrass/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonIotGreengrass/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonIotGreengrass/Models/InternalServerException.cs` |

### UntagResource1

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResource1Error>> UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource1Request` | `src/AmazonIotGreengrass/Requests/Tags/UntagResource1Request.cs` |
| `UntagResource1Error` | `src/AmazonIotGreengrass/Errors/UntagResource1Error.cs` |
| `BadRequestException` | `src/AmazonIotGreengrass/Models/BadRequestException.cs` |

