# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIotGreengrassClient](src/AmazonIotGreengrass/AmazonIotGreengrassClient.cs)

## Certificateauthorities

> Source: [Certificateauthorities](src/AmazonIotGreengrass/Api/Certificateauthorities.cs)

<details>
<summary><code>Task&lt;CreateGroupCertificateAuthorityResponse&gt; CreateGroupCertificateAuthority(CreateGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a CA for the group. If a CA already exists, it will rotate the existing CA.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificateauthorities.CreateGroupCertificateAuthority(
        new CreateGroupCertificateAuthorityRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type CreateGroupCertificateAuthorityResponse
}
catch (ApiException<CreateGroupCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Certificateauthorities.CreateGroupCertificateAuthorityAsResult(
    new CreateGroupCertificateAuthorityRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGroupCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupCertificateAuthorityRequest](src/AmazonIotGreengrass/Requests/Certificateauthorities/CreateGroupCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupCertificateAuthorityResponse](src/AmazonIotGreengrass/Models/CreateGroupCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateGroupCertificateAuthorityError](src/AmazonIotGreengrass/Errors/CreateGroupCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGroupCertificateAuthorityResponse, CreateGroupCertificateAuthorityError&gt;&gt; CreateGroupCertificateAuthorityAsResult(CreateGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupCertificateAuthorityResponse&gt; GetGroupCertificateAuthority(GetGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retreives the CA associated with a group. Returns the public key of the CA.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificateauthorities.GetGroupCertificateAuthority(
        new GetGroupCertificateAuthorityRequest
        {
            CertificateAuthorityId = "some example string",
            GroupId = "some example string",
        });
    // TODO: Handle 'response' of type GetGroupCertificateAuthorityResponse
}
catch (ApiException<GetGroupCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Certificateauthorities.GetGroupCertificateAuthorityAsResult(
    new GetGroupCertificateAuthorityRequest
    {
        CertificateAuthorityId = "some example string",
        GroupId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGroupCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupCertificateAuthorityRequest](src/AmazonIotGreengrass/Requests/Certificateauthorities/GetGroupCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupCertificateAuthorityResponse](src/AmazonIotGreengrass/Models/GetGroupCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetGroupCertificateAuthorityError](src/AmazonIotGreengrass/Errors/GetGroupCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGroupCertificateAuthorityResponse, GetGroupCertificateAuthorityError&gt;&gt; GetGroupCertificateAuthorityAsResult(GetGroupCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupCertificateConfigurationResponse&gt; GetGroupCertificateConfiguration(GetGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current configuration for the CA used by the group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificateauthorities.GetGroupCertificateConfiguration(
        new GetGroupCertificateConfigurationRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type GetGroupCertificateConfigurationResponse
}
catch (ApiException<GetGroupCertificateConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Certificateauthorities.GetGroupCertificateConfigurationAsResult(
    new GetGroupCertificateConfigurationRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGroupCertificateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupCertificateConfigurationRequest](src/AmazonIotGreengrass/Requests/Certificateauthorities/GetGroupCertificateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupCertificateConfigurationResponse](src/AmazonIotGreengrass/Models/GetGroupCertificateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetGroupCertificateConfigurationError](src/AmazonIotGreengrass/Errors/GetGroupCertificateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGroupCertificateConfigurationResponse, GetGroupCertificateConfigurationError&gt;&gt; GetGroupCertificateConfigurationAsResult(GetGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupCertificateAuthoritiesResponse&gt; ListGroupCertificateAuthorities(ListGroupCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current CAs for a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificateauthorities.ListGroupCertificateAuthorities(
        new ListGroupCertificateAuthoritiesRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type ListGroupCertificateAuthoritiesResponse
}
catch (ApiException<ListGroupCertificateAuthoritiesError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Certificateauthorities.ListGroupCertificateAuthoritiesAsResult(
    new ListGroupCertificateAuthoritiesRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupCertificateAuthoritiesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupCertificateAuthoritiesRequest](src/AmazonIotGreengrass/Requests/Certificateauthorities/ListGroupCertificateAuthoritiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupCertificateAuthoritiesResponse](src/AmazonIotGreengrass/Models/ListGroupCertificateAuthoritiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListGroupCertificateAuthoritiesError](src/AmazonIotGreengrass/Errors/ListGroupCertificateAuthoritiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupCertificateAuthoritiesResponse, ListGroupCertificateAuthoritiesError&gt;&gt; ListGroupCertificateAuthoritiesAsResult(ListGroupCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGroupCertificateConfigurationResponse&gt; UpdateGroupCertificateConfiguration(UpdateGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Certificate expiry time for a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificateauthorities.UpdateGroupCertificateConfiguration(
        new UpdateGroupCertificateConfigurationRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type UpdateGroupCertificateConfigurationResponse
}
catch (ApiException<UpdateGroupCertificateConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Certificateauthorities.UpdateGroupCertificateConfigurationAsResult(
    new UpdateGroupCertificateConfigurationRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateGroupCertificateConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupCertificateConfigurationRequest](src/AmazonIotGreengrass/Requests/Certificateauthorities/UpdateGroupCertificateConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGroupCertificateConfigurationResponse](src/AmazonIotGreengrass/Models/UpdateGroupCertificateConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupCertificateConfigurationError](src/AmazonIotGreengrass/Errors/UpdateGroupCertificateConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateGroupCertificateConfigurationResponse, UpdateGroupCertificateConfigurationError&gt;&gt; UpdateGroupCertificateConfigurationAsResult(UpdateGroupCertificateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Greengrass

> Source: [Greengrass](src/AmazonIotGreengrass/Api/Greengrass.cs)

<details>
<summary><code>Task&lt;AssociateServiceRoleToAccountResponse&gt; AssociateServiceRoleToAccount(AssociateServiceRoleToAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a Greengrass service role with IoT Greengrass for your Amazon Web Services account in this Amazon Web Services Region. IoT Greengrass uses this role to verify the identity of client devices and manage core device connectivity information. The role must include the AWSGreengrassResourceAccessRolePolicy managed policy or a custom policy that defines equivalent permissions for the IoT Greengrass features that you use. For more information, see Greengrass service role in the IoT Greengrass Version 2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.AssociateServiceRoleToAccount(new AssociateServiceRoleToAccountRequest());
    // TODO: Handle 'response' of type AssociateServiceRoleToAccountResponse
}
catch (ApiException<AssociateServiceRoleToAccountError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.AssociateServiceRoleToAccountAsResult(new AssociateServiceRoleToAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateServiceRoleToAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateServiceRoleToAccountRequest](src/AmazonIotGreengrass/Requests/Greengrass/AssociateServiceRoleToAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateServiceRoleToAccountResponse](src/AmazonIotGreengrass/Models/AssociateServiceRoleToAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[AssociateServiceRoleToAccountError](src/AmazonIotGreengrass/Errors/AssociateServiceRoleToAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateServiceRoleToAccountResponse, AssociateServiceRoleToAccountError&gt;&gt; AssociateServiceRoleToAccountAsResult(AssociateServiceRoleToAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchAssociateClientDeviceWithCoreDeviceResponse&gt; BatchAssociateClientDeviceWithCoreDevice(BatchAssociateClientDeviceWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a list of client devices with a core device. Use this API operation to specify which client devices can discover a core device through cloud discovery. With cloud discovery, client devices connect to IoT Greengrass to retrieve associated core devices' connectivity information and certificates. For more information, see Configure cloud discovery in the IoT Greengrass V2 Developer Guide. Client devices are local IoT devices that connect to and communicate with an IoT Greengrass core device over MQTT. You can connect client devices to a core device to sync MQTT messages and data to Amazon Web Services IoT Core and interact with client devices in Greengrass components. For more information, see Interact with local IoT devices in the IoT Greengrass V2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.BatchAssociateClientDeviceWithCoreDevice(
        new BatchAssociateClientDeviceWithCoreDeviceRequest { CoreDeviceThingName = "some example string" });
    // TODO: Handle 'response' of type BatchAssociateClientDeviceWithCoreDeviceResponse
}
catch (ApiException<BatchAssociateClientDeviceWithCoreDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.BatchAssociateClientDeviceWithCoreDeviceAsResult(
    new BatchAssociateClientDeviceWithCoreDeviceRequest { CoreDeviceThingName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchAssociateClientDeviceWithCoreDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateClientDeviceWithCoreDeviceRequest](src/AmazonIotGreengrass/Requests/Greengrass/BatchAssociateClientDeviceWithCoreDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateClientDeviceWithCoreDeviceResponse](src/AmazonIotGreengrass/Models/BatchAssociateClientDeviceWithCoreDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateClientDeviceWithCoreDeviceError](src/AmazonIotGreengrass/Errors/BatchAssociateClientDeviceWithCoreDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchAssociateClientDeviceWithCoreDeviceResponse, BatchAssociateClientDeviceWithCoreDeviceError&gt;&gt; BatchAssociateClientDeviceWithCoreDeviceAsResult(BatchAssociateClientDeviceWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateClientDeviceFromCoreDeviceResponse&gt; BatchDisassociateClientDeviceFromCoreDevice(BatchDisassociateClientDeviceFromCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a list of client devices from a core device. After you disassociate a client device from a core device, the client device won't be able to use cloud discovery to retrieve the core device's connectivity information and certificates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.BatchDisassociateClientDeviceFromCoreDevice(
        new BatchDisassociateClientDeviceFromCoreDeviceRequest { CoreDeviceThingName = "some example string" });
    // TODO: Handle 'response' of type BatchDisassociateClientDeviceFromCoreDeviceResponse
}
catch (ApiException<BatchDisassociateClientDeviceFromCoreDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.BatchDisassociateClientDeviceFromCoreDeviceAsResult(
    new BatchDisassociateClientDeviceFromCoreDeviceRequest { CoreDeviceThingName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDisassociateClientDeviceFromCoreDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateClientDeviceFromCoreDeviceRequest](src/AmazonIotGreengrass/Requests/Greengrass/BatchDisassociateClientDeviceFromCoreDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateClientDeviceFromCoreDeviceResponse](src/AmazonIotGreengrass/Models/BatchDisassociateClientDeviceFromCoreDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateClientDeviceFromCoreDeviceError](src/AmazonIotGreengrass/Errors/BatchDisassociateClientDeviceFromCoreDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDisassociateClientDeviceFromCoreDeviceResponse, BatchDisassociateClientDeviceFromCoreDeviceError&gt;&gt; BatchDisassociateClientDeviceFromCoreDeviceAsResult(BatchDisassociateClientDeviceFromCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelDeploymentResponse&gt; CancelDeployment(CancelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a deployment. This operation cancels the deployment for devices that haven't yet received it. If a device already received the deployment, this operation doesn't change anything for that device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CancelDeployment(new CancelDeploymentRequest
    {
        DeploymentId = "some example string",
    });
    // TODO: Handle 'response' of type CancelDeploymentResponse
}
catch (ApiException<CancelDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CancelDeploymentAsResult(new CancelDeploymentRequest
{
    DeploymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelDeploymentRequest](src/AmazonIotGreengrass/Requests/Greengrass/CancelDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelDeploymentResponse](src/AmazonIotGreengrass/Models/CancelDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CancelDeploymentError](src/AmazonIotGreengrass/Errors/CancelDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelDeploymentResponse, CancelDeploymentError&gt;&gt; CancelDeploymentAsResult(CancelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateComponentVersionResponse&gt; CreateComponentVersion(CreateComponentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a component. Components are software that run on Greengrass core devices. After you develop and test a component on your core device, you can use this operation to upload your component to IoT Greengrass. Then, you can deploy the component to other core devices. You can use this operation to do the following: Create components from recipes Create a component from a recipe, which is a file that defines the component's metadata, parameters, dependencies, lifecycle, artifacts, and platform capability. For more information, see IoT Greengrass component recipe reference in the IoT Greengrass V2 Developer Guide. To create a component from a recipe, specify inlineRecipe when you call this operation. Create components from Lambda functions Create a component from an Lambda function that runs on IoT Greengrass. This creates a recipe and artifacts from the Lambda function's deployment package. You can use this operation to migrate Lambda functions from IoT Greengrass V1 to IoT Greengrass V2. This function accepts Lambda functions in all supported versions of Python, Node.js, and Java runtimes. IoT Greengrass doesn't apply any additional restrictions on deprecated Lambda runtime versi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateComponentVersion(new CreateComponentVersionRequest());
    // TODO: Handle 'response' of type CreateComponentVersionResponse
}
catch (ApiException<CreateComponentVersionError> ex)
{
    if (ex.Error.TryGetRequestAlreadyInProgressException(out var error))
    {
        // TODO: Handle 'error' of type RequestAlreadyInProgressException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateComponentVersionAsResult(new CreateComponentVersionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateComponentVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRequestAlreadyInProgressException(out var payload))
    {
        // TODO: Handle 'payload' of type RequestAlreadyInProgressException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateComponentVersionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateComponentVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateComponentVersionResponse](src/AmazonIotGreengrass/Models/CreateComponentVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateComponentVersionError](src/AmazonIotGreengrass/Errors/CreateComponentVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateComponentVersionResponse, CreateComponentVersionError&gt;&gt; CreateComponentVersionAsResult(CreateComponentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateConnectorDefinitionResponse&gt; CreateConnectorDefinition(CreateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connector definition. You may provide the initial version of the connector definition now or use ''CreateConnectorDefinitionVersion'' at a later time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateConnectorDefinition(new CreateConnectorDefinitionRequest());
    // TODO: Handle 'response' of type CreateConnectorDefinitionResponse
}
catch (ApiException<CreateConnectorDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateConnectorDefinitionAsResult(new CreateConnectorDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectorDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectorDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateConnectorDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectorDefinitionResponse](src/AmazonIotGreengrass/Models/CreateConnectorDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorDefinitionError](src/AmazonIotGreengrass/Errors/CreateConnectorDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectorDefinitionResponse, CreateConnectorDefinitionError&gt;&gt; CreateConnectorDefinitionAsResult(CreateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCoreDefinitionResponse&gt; CreateCoreDefinition(CreateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a core definition. You may provide the initial version of the core definition now or use ''CreateCoreDefinitionVersion'' at a later time. Greengrass groups must each contain exactly one Greengrass core.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateCoreDefinition(new CreateCoreDefinitionRequest());
    // TODO: Handle 'response' of type CreateCoreDefinitionResponse
}
catch (ApiException<CreateCoreDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateCoreDefinitionAsResult(new CreateCoreDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCoreDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCoreDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateCoreDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCoreDefinitionResponse](src/AmazonIotGreengrass/Models/CreateCoreDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateCoreDefinitionError](src/AmazonIotGreengrass/Errors/CreateCoreDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCoreDefinitionResponse, CreateCoreDefinitionError&gt;&gt; CreateCoreDefinitionAsResult(CreateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDeploymentResponse&gt; CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a continuous deployment for a target, which is a Greengrass core device or group of core devices. When you add a new core device to a group of core devices that has a deployment, IoT Greengrass deploys that group's deployment to the new device. You can define one deployment for each target. When you create a new deployment for a target that has an existing deployment, you replace the previous deployment. IoT Greengrass applies the new deployment to the target devices. Every deployment has a revision number that indicates how many deployment revisions you define for a target. Use this operation to create a new revision of an existing deployment. For more information, see the Create deployments in the IoT Greengrass V2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateDeployment(new CreateDeploymentRequest());
    // TODO: Handle 'response' of type CreateDeploymentResponse
}
catch (ApiException<CreateDeploymentError> ex)
{
    if (ex.Error.TryGetRequestAlreadyInProgressException(out var error))
    {
        // TODO: Handle 'error' of type RequestAlreadyInProgressException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateDeploymentAsResult(new CreateDeploymentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRequestAlreadyInProgressException(out var payload))
    {
        // TODO: Handle 'payload' of type RequestAlreadyInProgressException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeploymentResponse](src/AmazonIotGreengrass/Models/CreateDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentError](src/AmazonIotGreengrass/Errors/CreateDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeploymentResponse, CreateDeploymentError&gt;&gt; CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDeviceDefinitionResponse&gt; CreateDeviceDefinition(CreateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a device definition. You may provide the initial version of the device definition now or use ''CreateDeviceDefinitionVersion'' at a later time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateDeviceDefinition(new CreateDeviceDefinitionRequest());
    // TODO: Handle 'response' of type CreateDeviceDefinitionResponse
}
catch (ApiException<CreateDeviceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateDeviceDefinitionAsResult(new CreateDeviceDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeviceDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeviceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateDeviceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeviceDefinitionResponse](src/AmazonIotGreengrass/Models/CreateDeviceDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateDeviceDefinitionError](src/AmazonIotGreengrass/Errors/CreateDeviceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeviceDefinitionResponse, CreateDeviceDefinitionError&gt;&gt; CreateDeviceDefinitionAsResult(CreateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFunctionDefinitionResponse&gt; CreateFunctionDefinition(CreateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Lambda function definition which contains a list of Lambda functions and their configurations to be used in a group. You can create an initial version of the definition by providing a list of Lambda functions and their configurations now, or use ''CreateFunctionDefinitionVersion'' later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateFunctionDefinition(new CreateFunctionDefinitionRequest());
    // TODO: Handle 'response' of type CreateFunctionDefinitionResponse
}
catch (ApiException<CreateFunctionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateFunctionDefinitionAsResult(new CreateFunctionDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFunctionDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFunctionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateFunctionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFunctionDefinitionResponse](src/AmazonIotGreengrass/Models/CreateFunctionDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateFunctionDefinitionError](src/AmazonIotGreengrass/Errors/CreateFunctionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFunctionDefinitionResponse, CreateFunctionDefinitionError&gt;&gt; CreateFunctionDefinitionAsResult(CreateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateGroupResponse&gt; CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a group. You may provide the initial version of the group or use ''CreateGroupVersion'' at a later time. Tip: You can use the ''gg_group_setup'' package (https://github.com/awslabs/aws-greengrass-group-setup) as a library or command-line application to create and deploy Greengrass groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateGroup(new CreateGroupRequest());
    // TODO: Handle 'response' of type CreateGroupResponse
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateGroupAsResult(new CreateGroupRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupResponse](src/AmazonIotGreengrass/Models/CreateGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonIotGreengrass/Errors/CreateGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGroupResponse, CreateGroupError&gt;&gt; CreateGroupAsResult(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLoggerDefinitionResponse&gt; CreateLoggerDefinition(CreateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a logger definition. You may provide the initial version of the logger definition now or use ''CreateLoggerDefinitionVersion'' at a later time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateLoggerDefinition(new CreateLoggerDefinitionRequest());
    // TODO: Handle 'response' of type CreateLoggerDefinitionResponse
}
catch (ApiException<CreateLoggerDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateLoggerDefinitionAsResult(new CreateLoggerDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLoggerDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoggerDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateLoggerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLoggerDefinitionResponse](src/AmazonIotGreengrass/Models/CreateLoggerDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateLoggerDefinitionError](src/AmazonIotGreengrass/Errors/CreateLoggerDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLoggerDefinitionResponse, CreateLoggerDefinitionError&gt;&gt; CreateLoggerDefinitionAsResult(CreateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateResourceDefinitionResponse&gt; CreateResourceDefinition(CreateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a resource definition which contains a list of resources to be used in a group. You can create an initial version of the definition by providing a list of resources now, or use ''CreateResourceDefinitionVersion'' later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateResourceDefinition(new CreateResourceDefinitionRequest());
    // TODO: Handle 'response' of type CreateResourceDefinitionResponse
}
catch (ApiException<CreateResourceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateResourceDefinitionAsResult(new CreateResourceDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateResourceDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResourceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateResourceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateResourceDefinitionResponse](src/AmazonIotGreengrass/Models/CreateResourceDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateResourceDefinitionError](src/AmazonIotGreengrass/Errors/CreateResourceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateResourceDefinitionResponse, CreateResourceDefinitionError&gt;&gt; CreateResourceDefinitionAsResult(CreateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSoftwareUpdateJobResponse&gt; CreateSoftwareUpdateJob(CreateSoftwareUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a software update for a core or group of cores (specified as an IoT thing group.) Use this to update the OTA Agent as well as the Greengrass core software. It makes use of the IoT Jobs feature which provides additional commands to manage a Greengrass core software update job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateSoftwareUpdateJob(new CreateSoftwareUpdateJobRequest());
    // TODO: Handle 'response' of type CreateSoftwareUpdateJobResponse
}
catch (ApiException<CreateSoftwareUpdateJobError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateSoftwareUpdateJobAsResult(new CreateSoftwareUpdateJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSoftwareUpdateJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSoftwareUpdateJobRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateSoftwareUpdateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSoftwareUpdateJobResponse](src/AmazonIotGreengrass/Models/CreateSoftwareUpdateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateSoftwareUpdateJobError](src/AmazonIotGreengrass/Errors/CreateSoftwareUpdateJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSoftwareUpdateJobResponse, CreateSoftwareUpdateJobError&gt;&gt; CreateSoftwareUpdateJobAsResult(CreateSoftwareUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSubscriptionDefinitionResponse&gt; CreateSubscriptionDefinition(CreateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a subscription definition. You may provide the initial version of the subscription definition now or use ''CreateSubscriptionDefinitionVersion'' at a later time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.CreateSubscriptionDefinition(new CreateSubscriptionDefinitionRequest());
    // TODO: Handle 'response' of type CreateSubscriptionDefinitionResponse
}
catch (ApiException<CreateSubscriptionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.CreateSubscriptionDefinitionAsResult(new CreateSubscriptionDefinitionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSubscriptionDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/CreateSubscriptionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionDefinitionResponse](src/AmazonIotGreengrass/Models/CreateSubscriptionDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionDefinitionError](src/AmazonIotGreengrass/Errors/CreateSubscriptionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSubscriptionDefinitionResponse, CreateSubscriptionDefinitionError&gt;&gt; CreateSubscriptionDefinitionAsResult(CreateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteComponent(DeleteComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a version of a component from IoT Greengrass. This operation deletes the component's recipe and artifacts. As a result, deployments that refer to this component version will fail. If you have deployments that use this component version, you can remove the component from the deployment or update the deployment to use a valid version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteComponent(new DeleteComponentRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteComponentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteComponentAsResult(new DeleteComponentRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteComponentRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteComponentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteComponentError](src/AmazonIotGreengrass/Errors/DeleteComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteComponentError&gt;&gt; DeleteComponentAsResult(DeleteComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConnectorDefinition(DeleteConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a connector definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteConnectorDefinition(new DeleteConnectorDefinitionRequest
    {
        ConnectorDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConnectorDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteConnectorDefinitionAsResult(new DeleteConnectorDefinitionRequest
{
    ConnectorDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectorDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteConnectorDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectorDefinitionError](src/AmazonIotGreengrass/Errors/DeleteConnectorDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteConnectorDefinitionError&gt;&gt; DeleteConnectorDefinitionAsResult(DeleteConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCoreDefinition(DeleteCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a core definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteCoreDefinition(new DeleteCoreDefinitionRequest
    {
        CoreDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCoreDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteCoreDefinitionAsResult(new DeleteCoreDefinitionRequest
{
    CoreDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCoreDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteCoreDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteCoreDefinitionError](src/AmazonIotGreengrass/Errors/DeleteCoreDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteCoreDefinitionError&gt;&gt; DeleteCoreDefinitionAsResult(DeleteCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteCoreDevice(DeleteCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Greengrass core device, which is an IoT thing. This operation removes the core device from the list of core devices. This operation doesn't delete the IoT thing. For more information about how to delete the IoT thing, see DeleteThing in the IoT API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteCoreDevice(new DeleteCoreDeviceRequest
    {
        CoreDeviceThingName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteCoreDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteCoreDeviceAsResult(new DeleteCoreDeviceRequest
{
    CoreDeviceThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCoreDeviceRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteCoreDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteCoreDeviceError](src/AmazonIotGreengrass/Errors/DeleteCoreDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteCoreDeviceError&gt;&gt; DeleteCoreDeviceAsResult(DeleteCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteDeployment(DeleteDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a deployment. To delete an active deployment, you must first cancel it. For more information, see CancelDeployment. Deleting a deployment doesn't affect core devices that run that deployment, because core devices store the deployment's configuration on the device. Additionally, core devices can roll back to a previous deployment that has been deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteDeployment(new DeleteDeploymentRequest
    {
        DeploymentId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteDeploymentAsResult(new DeleteDeploymentRequest
{
    DeploymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeploymentRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteDeploymentError](src/AmazonIotGreengrass/Errors/DeleteDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteDeploymentError&gt;&gt; DeleteDeploymentAsResult(DeleteDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDeviceDefinition(DeleteDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a device definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteDeviceDefinition(new DeleteDeviceDefinitionRequest
    {
        DeviceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDeviceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteDeviceDefinitionAsResult(new DeleteDeviceDefinitionRequest
{
    DeviceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeviceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteDeviceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteDeviceDefinitionError](src/AmazonIotGreengrass/Errors/DeleteDeviceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteDeviceDefinitionError&gt;&gt; DeleteDeviceDefinitionAsResult(DeleteDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFunctionDefinition(DeleteFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Lambda function definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteFunctionDefinition(new DeleteFunctionDefinitionRequest
    {
        FunctionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFunctionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteFunctionDefinitionAsResult(new DeleteFunctionDefinitionRequest
{
    FunctionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFunctionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteFunctionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteFunctionDefinitionError](src/AmazonIotGreengrass/Errors/DeleteFunctionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFunctionDefinitionError&gt;&gt; DeleteFunctionDefinitionAsResult(DeleteFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteGroup(new DeleteGroupRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteGroupAsResult(new DeleteGroupRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonIotGreengrass/Errors/DeleteGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteGroupError&gt;&gt; DeleteGroupAsResult(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLoggerDefinition(DeleteLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a logger definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteLoggerDefinition(new DeleteLoggerDefinitionRequest
    {
        LoggerDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLoggerDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteLoggerDefinitionAsResult(new DeleteLoggerDefinitionRequest
{
    LoggerDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLoggerDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteLoggerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteLoggerDefinitionError](src/AmazonIotGreengrass/Errors/DeleteLoggerDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLoggerDefinitionError&gt;&gt; DeleteLoggerDefinitionAsResult(DeleteLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResourceDefinition(DeleteResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteResourceDefinition(new DeleteResourceDefinitionRequest
    {
        ResourceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResourceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteResourceDefinitionAsResult(new DeleteResourceDefinitionRequest
{
    ResourceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteResourceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteResourceDefinitionError](src/AmazonIotGreengrass/Errors/DeleteResourceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteResourceDefinitionError&gt;&gt; DeleteResourceDefinitionAsResult(DeleteResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSubscriptionDefinition(DeleteSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subscription definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DeleteSubscriptionDefinition(new DeleteSubscriptionDefinitionRequest
    {
        SubscriptionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSubscriptionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DeleteSubscriptionDefinitionAsResult(new DeleteSubscriptionDefinitionRequest
{
    SubscriptionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubscriptionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/DeleteSubscriptionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DeleteSubscriptionDefinitionError](src/AmazonIotGreengrass/Errors/DeleteSubscriptionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteSubscriptionDefinitionError&gt;&gt; DeleteSubscriptionDefinitionAsResult(DeleteSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeComponentResponse&gt; DescribeComponent(DescribeComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a version of a component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DescribeComponent(new DescribeComponentRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeComponentResponse
}
catch (ApiException<DescribeComponentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DescribeComponentAsResult(new DescribeComponentRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeComponentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComponentRequest](src/AmazonIotGreengrass/Requests/Greengrass/DescribeComponentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeComponentResponse](src/AmazonIotGreengrass/Models/DescribeComponentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DescribeComponentError](src/AmazonIotGreengrass/Errors/DescribeComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeComponentResponse, DescribeComponentError&gt;&gt; DescribeComponentAsResult(DescribeComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateServiceRoleFromAccountResponse&gt; DisassociateServiceRoleFromAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the Greengrass service role from IoT Greengrass for your Amazon Web Services account in this Amazon Web Services Region. Without a service role, IoT Greengrass can't verify the identity of client devices or manage core device connectivity information. For more information, see Greengrass service role in the IoT Greengrass Version 2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.DisassociateServiceRoleFromAccount();
    // TODO: Handle 'response' of type DisassociateServiceRoleFromAccountResponse
}
catch (ApiException<DisassociateServiceRoleFromAccountError> ex)
{
    if (ex.Error.TryGetInternalServerException(out var error))
    {
        // TODO: Handle 'error' of type InternalServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.DisassociateServiceRoleFromAccountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateServiceRoleFromAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInternalServerException(out var payload))
    {
        // TODO: Handle 'payload' of type InternalServerException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateServiceRoleFromAccountResponse](src/AmazonIotGreengrass/Models/DisassociateServiceRoleFromAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DisassociateServiceRoleFromAccountError](src/AmazonIotGreengrass/Errors/DisassociateServiceRoleFromAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateServiceRoleFromAccountResponse, DisassociateServiceRoleFromAccountError&gt;&gt; DisassociateServiceRoleFromAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetComponentResponse&gt; GetComponent(GetComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the recipe for a version of a component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetComponent(new GetComponentRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type GetComponentResponse
}
catch (ApiException<GetComponentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetComponentAsResult(new GetComponentRequest { Arn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetComponentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComponentRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetComponentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetComponentResponse](src/AmazonIotGreengrass/Models/GetComponentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetComponentError](src/AmazonIotGreengrass/Errors/GetComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetComponentResponse, GetComponentError&gt;&gt; GetComponentAsResult(GetComponentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetComponentVersionArtifactResponse&gt; GetComponentVersionArtifact(GetComponentVersionArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the pre-signed URL to download a public or a Lambda component artifact. Core devices call this operation to identify the URL that they can use to download an artifact to install.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetComponentVersionArtifact(new GetComponentVersionArtifactRequest
    {
        Arn = "some example string",
        ArtifactName = "some example string",
    });
    // TODO: Handle 'response' of type GetComponentVersionArtifactResponse
}
catch (ApiException<GetComponentVersionArtifactError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetComponentVersionArtifactAsResult(new GetComponentVersionArtifactRequest
{
    Arn = "some example string",
    ArtifactName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetComponentVersionArtifactResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComponentVersionArtifactRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetComponentVersionArtifactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetComponentVersionArtifactResponse](src/AmazonIotGreengrass/Models/GetComponentVersionArtifactResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetComponentVersionArtifactError](src/AmazonIotGreengrass/Errors/GetComponentVersionArtifactError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetComponentVersionArtifactResponse, GetComponentVersionArtifactError&gt;&gt; GetComponentVersionArtifactAsResult(GetComponentVersionArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectivityInfoResponse&gt; GetConnectivityInfo(GetConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves connectivity information for a Greengrass core device. Connectivity information includes endpoints and ports where client devices can connect to an MQTT broker on the core device. When a client device calls the IoT Greengrass discovery API, IoT Greengrass returns connectivity information for all of the core devices where the client device can connect. For more information, see Connect client devices to core devices in the IoT Greengrass Version 2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetConnectivityInfo(new GetConnectivityInfoRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectivityInfoResponse
}
catch (ApiException<GetConnectivityInfoError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetConnectivityInfoAsResult(new GetConnectivityInfoRequest
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectivityInfoResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectivityInfoRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetConnectivityInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectivityInfoResponse](src/AmazonIotGreengrass/Models/GetConnectivityInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetConnectivityInfoError](src/AmazonIotGreengrass/Errors/GetConnectivityInfoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectivityInfoResponse, GetConnectivityInfoError&gt;&gt; GetConnectivityInfoAsResult(GetConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GreengrassGetConnectivityInfoResponse&gt; GetConnectivityInfo1(GetConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the connectivity information for a core.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetConnectivityInfo1(new GetConnectivityInfo1Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type GreengrassGetConnectivityInfoResponse
}
catch (ApiException<GetConnectivityInfo1Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetConnectivityInfo1AsResult(new GetConnectivityInfo1Request
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GreengrassGetConnectivityInfoResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectivityInfo1Request](src/AmazonIotGreengrass/Requests/Greengrass/GetConnectivityInfo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GreengrassGetConnectivityInfoResponse](src/AmazonIotGreengrass/Models/GreengrassGetConnectivityInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetConnectivityInfo1Error](src/AmazonIotGreengrass/Errors/GetConnectivityInfo1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GreengrassGetConnectivityInfoResponse, GetConnectivityInfo1Error&gt;&gt; GetConnectivityInfo1AsResult(GetConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectorDefinitionResponse&gt; GetConnectorDefinition(GetConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a connector definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetConnectorDefinition(new GetConnectorDefinitionRequest
    {
        ConnectorDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectorDefinitionResponse
}
catch (ApiException<GetConnectorDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetConnectorDefinitionAsResult(new GetConnectorDefinitionRequest
{
    ConnectorDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectorDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectorDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetConnectorDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectorDefinitionResponse](src/AmazonIotGreengrass/Models/GetConnectorDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetConnectorDefinitionError](src/AmazonIotGreengrass/Errors/GetConnectorDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectorDefinitionResponse, GetConnectorDefinitionError&gt;&gt; GetConnectorDefinitionAsResult(GetConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreDefinitionResponse&gt; GetCoreDefinition(GetCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a core definition version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetCoreDefinition(new GetCoreDefinitionRequest
    {
        CoreDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoreDefinitionResponse
}
catch (ApiException<GetCoreDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetCoreDefinitionAsResult(new GetCoreDefinitionRequest
{
    CoreDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetCoreDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreDefinitionResponse](src/AmazonIotGreengrass/Models/GetCoreDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetCoreDefinitionError](src/AmazonIotGreengrass/Errors/GetCoreDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreDefinitionResponse, GetCoreDefinitionError&gt;&gt; GetCoreDefinitionAsResult(GetCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreDeviceResponse&gt; GetCoreDevice(GetCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata for a Greengrass core device. IoT Greengrass relies on individual devices to send status updates to the Amazon Web Services Cloud. If the IoT Greengrass Core software isn't running on the device, or if device isn't connected to the Amazon Web Services Cloud, then the reported status of that device might not reflect its current status. The status timestamp indicates when the device status was last updated. Core devices send status updates at the following times: When the IoT Greengrass Core software starts When the core device receives a deployment from the Amazon Web Services Cloud When the status of any component on the core device becomes BROKEN At a regular interval that you can configure, which defaults to 24 hours For IoT Greengrass Core v2.7.0, the core device sends status updates upon local deployment and cloud deployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetCoreDevice(new GetCoreDeviceRequest
    {
        CoreDeviceThingName = "some example string",
    });
    // TODO: Handle 'response' of type GetCoreDeviceResponse
}
catch (ApiException<GetCoreDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetCoreDeviceAsResult(new GetCoreDeviceRequest
{
    CoreDeviceThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreDeviceRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetCoreDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreDeviceResponse](src/AmazonIotGreengrass/Models/GetCoreDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetCoreDeviceError](src/AmazonIotGreengrass/Errors/GetCoreDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreDeviceResponse, GetCoreDeviceError&gt;&gt; GetCoreDeviceAsResult(GetCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeploymentResponse&gt; GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a deployment. Deployments define the components that run on Greengrass core devices.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetDeployment(new GetDeploymentRequest
    {
        DeploymentId = "some example string",
    });
    // TODO: Handle 'response' of type GetDeploymentResponse
}
catch (ApiException<GetDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetDeploymentAsResult(new GetDeploymentRequest
{
    DeploymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeploymentResponse](src/AmazonIotGreengrass/Models/GetDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentError](src/AmazonIotGreengrass/Errors/GetDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDeploymentResponse, GetDeploymentError&gt;&gt; GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeviceDefinitionResponse&gt; GetDeviceDefinition(GetDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a device definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetDeviceDefinition(new GetDeviceDefinitionRequest
    {
        DeviceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetDeviceDefinitionResponse
}
catch (ApiException<GetDeviceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetDeviceDefinitionAsResult(new GetDeviceDefinitionRequest
{
    DeviceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDeviceDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeviceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetDeviceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeviceDefinitionResponse](src/AmazonIotGreengrass/Models/GetDeviceDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetDeviceDefinitionError](src/AmazonIotGreengrass/Errors/GetDeviceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDeviceDefinitionResponse, GetDeviceDefinitionError&gt;&gt; GetDeviceDefinitionAsResult(GetDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFunctionDefinitionResponse&gt; GetFunctionDefinition(GetFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a Lambda function definition, including its creation time and latest version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetFunctionDefinition(new GetFunctionDefinitionRequest
    {
        FunctionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetFunctionDefinitionResponse
}
catch (ApiException<GetFunctionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetFunctionDefinitionAsResult(new GetFunctionDefinitionRequest
{
    FunctionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFunctionDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFunctionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetFunctionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFunctionDefinitionResponse](src/AmazonIotGreengrass/Models/GetFunctionDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetFunctionDefinitionError](src/AmazonIotGreengrass/Errors/GetFunctionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFunctionDefinitionResponse, GetFunctionDefinitionError&gt;&gt; GetFunctionDefinitionAsResult(GetFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupResponse&gt; GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetGroup(new GetGroupRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type GetGroupResponse
}
catch (ApiException<GetGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetGroupAsResult(new GetGroupRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupResponse](src/AmazonIotGreengrass/Models/GetGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetGroupError](src/AmazonIotGreengrass/Errors/GetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGroupResponse, GetGroupError&gt;&gt; GetGroupAsResult(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLoggerDefinitionResponse&gt; GetLoggerDefinition(GetLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a logger definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetLoggerDefinition(new GetLoggerDefinitionRequest
    {
        LoggerDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetLoggerDefinitionResponse
}
catch (ApiException<GetLoggerDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetLoggerDefinitionAsResult(new GetLoggerDefinitionRequest
{
    LoggerDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLoggerDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoggerDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetLoggerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLoggerDefinitionResponse](src/AmazonIotGreengrass/Models/GetLoggerDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetLoggerDefinitionError](src/AmazonIotGreengrass/Errors/GetLoggerDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLoggerDefinitionResponse, GetLoggerDefinitionError&gt;&gt; GetLoggerDefinitionAsResult(GetLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceDefinitionResponse&gt; GetResourceDefinition(GetResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a resource definition, including its creation time and latest version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetResourceDefinition(new GetResourceDefinitionRequest
    {
        ResourceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetResourceDefinitionResponse
}
catch (ApiException<GetResourceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetResourceDefinitionAsResult(new GetResourceDefinitionRequest
{
    ResourceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourceDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetResourceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceDefinitionResponse](src/AmazonIotGreengrass/Models/GetResourceDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetResourceDefinitionError](src/AmazonIotGreengrass/Errors/GetResourceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourceDefinitionResponse, GetResourceDefinitionError&gt;&gt; GetResourceDefinitionAsResult(GetResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServiceRoleForAccountResponse&gt; GetServiceRoleForAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the service role associated with IoT Greengrass for your Amazon Web Services account in this Amazon Web Services Region. IoT Greengrass uses this role to verify the identity of client devices and manage core device connectivity information. For more information, see Greengrass service role in the IoT Greengrass Version 2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetServiceRoleForAccount();
    // TODO: Handle 'response' of type GetServiceRoleForAccountResponse
}
catch (ApiException<GetServiceRoleForAccountError> ex)
{
    if (ex.Error.TryGetInternalServerException(out var error))
    {
        // TODO: Handle 'error' of type InternalServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetServiceRoleForAccountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetServiceRoleForAccountResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInternalServerException(out var payload))
    {
        // TODO: Handle 'payload' of type InternalServerException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServiceRoleForAccountResponse](src/AmazonIotGreengrass/Models/GetServiceRoleForAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetServiceRoleForAccountError](src/AmazonIotGreengrass/Errors/GetServiceRoleForAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetServiceRoleForAccountResponse, GetServiceRoleForAccountError&gt;&gt; GetServiceRoleForAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionDefinitionResponse&gt; GetSubscriptionDefinition(GetSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a subscription definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.GetSubscriptionDefinition(new GetSubscriptionDefinitionRequest
    {
        SubscriptionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionDefinitionResponse
}
catch (ApiException<GetSubscriptionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.GetSubscriptionDefinitionAsResult(new GetSubscriptionDefinitionRequest
{
    SubscriptionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSubscriptionDefinitionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/GetSubscriptionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionDefinitionResponse](src/AmazonIotGreengrass/Models/GetSubscriptionDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionDefinitionError](src/AmazonIotGreengrass/Errors/GetSubscriptionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSubscriptionDefinitionResponse, GetSubscriptionDefinitionError&gt;&gt; GetSubscriptionDefinitionAsResult(GetSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBulkDeploymentsResponse&gt; ListBulkDeployments(ListBulkDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of bulk deployments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListBulkDeployments(new ListBulkDeploymentsRequest());
    // TODO: Handle 'response' of type ListBulkDeploymentsResponse
}
catch (ApiException<ListBulkDeploymentsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListBulkDeploymentsAsResult(new ListBulkDeploymentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBulkDeploymentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBulkDeploymentsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListBulkDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBulkDeploymentsResponse](src/AmazonIotGreengrass/Models/ListBulkDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListBulkDeploymentsError](src/AmazonIotGreengrass/Errors/ListBulkDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBulkDeploymentsResponse, ListBulkDeploymentsError&gt;&gt; ListBulkDeploymentsAsResult(ListBulkDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClientDevicesAssociatedWithCoreDeviceResponse&gt; ListClientDevicesAssociatedWithCoreDevice(ListClientDevicesAssociatedWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of client devices that are associated with a core device.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListClientDevicesAssociatedWithCoreDevice(
        new ListClientDevicesAssociatedWithCoreDeviceRequest { CoreDeviceThingName = "some example string" });
    // TODO: Handle 'response' of type ListClientDevicesAssociatedWithCoreDeviceResponse
}
catch (ApiException<ListClientDevicesAssociatedWithCoreDeviceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListClientDevicesAssociatedWithCoreDeviceAsResult(
    new ListClientDevicesAssociatedWithCoreDeviceRequest { CoreDeviceThingName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClientDevicesAssociatedWithCoreDeviceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClientDevicesAssociatedWithCoreDeviceRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListClientDevicesAssociatedWithCoreDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClientDevicesAssociatedWithCoreDeviceResponse](src/AmazonIotGreengrass/Models/ListClientDevicesAssociatedWithCoreDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListClientDevicesAssociatedWithCoreDeviceError](src/AmazonIotGreengrass/Errors/ListClientDevicesAssociatedWithCoreDeviceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClientDevicesAssociatedWithCoreDeviceResponse, ListClientDevicesAssociatedWithCoreDeviceError&gt;&gt; ListClientDevicesAssociatedWithCoreDeviceAsResult(ListClientDevicesAssociatedWithCoreDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComponentVersionsResponse&gt; ListComponentVersions(ListComponentVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of all versions for a component. Greater versions are listed first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListComponentVersions(new ListComponentVersionsRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type ListComponentVersionsResponse
}
catch (ApiException<ListComponentVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListComponentVersionsAsResult(new ListComponentVersionsRequest
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListComponentVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComponentVersionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListComponentVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComponentVersionsResponse](src/AmazonIotGreengrass/Models/ListComponentVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListComponentVersionsError](src/AmazonIotGreengrass/Errors/ListComponentVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListComponentVersionsResponse, ListComponentVersionsError&gt;&gt; ListComponentVersionsAsResult(ListComponentVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComponentsResponse&gt; ListComponents(ListComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of component summaries. This list includes components that you have permission to view.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListComponents(new ListComponentsRequest());
    // TODO: Handle 'response' of type ListComponentsResponse
}
catch (ApiException<ListComponentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListComponentsAsResult(new ListComponentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListComponentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComponentsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListComponentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComponentsResponse](src/AmazonIotGreengrass/Models/ListComponentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListComponentsError](src/AmazonIotGreengrass/Errors/ListComponentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListComponentsResponse, ListComponentsError&gt;&gt; ListComponentsAsResult(ListComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorDefinitionsResponse&gt; ListConnectorDefinitions(ListConnectorDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of connector definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListConnectorDefinitions(new ListConnectorDefinitionsRequest());
    // TODO: Handle 'response' of type ListConnectorDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListConnectorDefinitionsAsResult(new ListConnectorDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListConnectorDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorDefinitionsResponse](src/AmazonIotGreengrass/Models/ListConnectorDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorDefinitionsResponse, RawError&gt;&gt; ListConnectorDefinitionsAsResult(ListConnectorDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreDefinitionsResponse&gt; ListCoreDefinitions(ListCoreDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of core definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListCoreDefinitions(new ListCoreDefinitionsRequest());
    // TODO: Handle 'response' of type ListCoreDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListCoreDefinitionsAsResult(new ListCoreDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListCoreDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreDefinitionsResponse](src/AmazonIotGreengrass/Models/ListCoreDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreDefinitionsResponse, RawError&gt;&gt; ListCoreDefinitionsAsResult(ListCoreDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreDevicesResponse&gt; ListCoreDevices(ListCoreDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of Greengrass core devices. IoT Greengrass relies on individual devices to send status updates to the Amazon Web Services Cloud. If the IoT Greengrass Core software isn't running on the device, or if device isn't connected to the Amazon Web Services Cloud, then the reported status of that device might not reflect its current status. The status timestamp indicates when the device status was last updated. Core devices send status updates at the following times: When the IoT Greengrass Core software starts When the core device receives a deployment from the Amazon Web Services Cloud For Greengrass nucleus 2.12.2 and earlier, the core device sends status updates when the status of any component on the core device becomes ERRORED or BROKEN. For Greengrass nucleus 2.12.3 and later, the core device sends status updates when the status of any component on the core device becomes ERRORED, BROKEN, RUNNING, or FINISHED. At a regular interval that you can configure, which defaults to 24 hours For IoT Greengrass Core v2.7.0, the core device sends status updates upon local deployment and cloud deployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListCoreDevices(new ListCoreDevicesRequest());
    // TODO: Handle 'response' of type ListCoreDevicesResponse
}
catch (ApiException<ListCoreDevicesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListCoreDevicesAsResult(new ListCoreDevicesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreDevicesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreDevicesRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListCoreDevicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreDevicesResponse](src/AmazonIotGreengrass/Models/ListCoreDevicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListCoreDevicesError](src/AmazonIotGreengrass/Errors/ListCoreDevicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreDevicesResponse, ListCoreDevicesError&gt;&gt; ListCoreDevicesAsResult(ListCoreDevicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDeploymentsResponse&gt; ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of deployments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListDeployments(new ListDeploymentsRequest());
    // TODO: Handle 'response' of type ListDeploymentsResponse
}
catch (ApiException<ListDeploymentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListDeploymentsAsResult(new ListDeploymentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDeploymentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDeploymentsResponse](src/AmazonIotGreengrass/Models/ListDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentsError](src/AmazonIotGreengrass/Errors/ListDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDeploymentsResponse, ListDeploymentsError&gt;&gt; ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDeviceDefinitionsResponse&gt; ListDeviceDefinitions(ListDeviceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of device definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListDeviceDefinitions(new ListDeviceDefinitionsRequest());
    // TODO: Handle 'response' of type ListDeviceDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListDeviceDefinitionsAsResult(new ListDeviceDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDeviceDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeviceDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListDeviceDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDeviceDefinitionsResponse](src/AmazonIotGreengrass/Models/ListDeviceDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDeviceDefinitionsResponse, RawError&gt;&gt; ListDeviceDefinitionsAsResult(ListDeviceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEffectiveDeploymentsResponse&gt; ListEffectiveDeployments(ListEffectiveDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of deployment jobs that IoT Greengrass sends to Greengrass core devices.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListEffectiveDeployments(new ListEffectiveDeploymentsRequest
    {
        CoreDeviceThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListEffectiveDeploymentsResponse
}
catch (ApiException<ListEffectiveDeploymentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListEffectiveDeploymentsAsResult(new ListEffectiveDeploymentsRequest
{
    CoreDeviceThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEffectiveDeploymentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEffectiveDeploymentsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListEffectiveDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEffectiveDeploymentsResponse](src/AmazonIotGreengrass/Models/ListEffectiveDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListEffectiveDeploymentsError](src/AmazonIotGreengrass/Errors/ListEffectiveDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEffectiveDeploymentsResponse, ListEffectiveDeploymentsError&gt;&gt; ListEffectiveDeploymentsAsResult(ListEffectiveDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFunctionDefinitionsResponse&gt; ListFunctionDefinitions(ListFunctionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of Lambda function definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListFunctionDefinitions(new ListFunctionDefinitionsRequest());
    // TODO: Handle 'response' of type ListFunctionDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListFunctionDefinitionsAsResult(new ListFunctionDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFunctionDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFunctionDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListFunctionDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFunctionDefinitionsResponse](src/AmazonIotGreengrass/Models/ListFunctionDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFunctionDefinitionsResponse, RawError&gt;&gt; ListFunctionDefinitionsAsResult(ListFunctionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupsResponse&gt; ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListGroups(new ListGroupsRequest());
    // TODO: Handle 'response' of type ListGroupsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListGroupsAsResult(new ListGroupsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsResponse](src/AmazonIotGreengrass/Models/ListGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupsResponse, RawError&gt;&gt; ListGroupsAsResult(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInstalledComponentsResponse&gt; ListInstalledComponents(ListInstalledComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of the components that a Greengrass core device runs. By default, this list doesn't include components that are deployed as dependencies of other components. To include dependencies in the response, set the topologyFilter parameter to ALL. IoT Greengrass relies on individual devices to send status updates to the Amazon Web Services Cloud. If the IoT Greengrass Core software isn't running on the device, or if device isn't connected to the Amazon Web Services Cloud, then the reported status of that device might not reflect its current status. The status timestamp indicates when the device status was last updated. Core devices send status updates at the following times: When the IoT Greengrass Core software starts When the core device receives a deployment from the Amazon Web Services Cloud When the status of any component on the core device becomes BROKEN At a regular interval that you can configure, which defaults to 24 hours For IoT Greengrass Core v2.7.0, the core device sends status updates upon local deployment and cloud deployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListInstalledComponents(new ListInstalledComponentsRequest
    {
        CoreDeviceThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListInstalledComponentsResponse
}
catch (ApiException<ListInstalledComponentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListInstalledComponentsAsResult(new ListInstalledComponentsRequest
{
    CoreDeviceThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInstalledComponentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstalledComponentsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListInstalledComponentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInstalledComponentsResponse](src/AmazonIotGreengrass/Models/ListInstalledComponentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListInstalledComponentsError](src/AmazonIotGreengrass/Errors/ListInstalledComponentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInstalledComponentsResponse, ListInstalledComponentsError&gt;&gt; ListInstalledComponentsAsResult(ListInstalledComponentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLoggerDefinitionsResponse&gt; ListLoggerDefinitions(ListLoggerDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of logger definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListLoggerDefinitions(new ListLoggerDefinitionsRequest());
    // TODO: Handle 'response' of type ListLoggerDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListLoggerDefinitionsAsResult(new ListLoggerDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLoggerDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLoggerDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListLoggerDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLoggerDefinitionsResponse](src/AmazonIotGreengrass/Models/ListLoggerDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLoggerDefinitionsResponse, RawError&gt;&gt; ListLoggerDefinitionsAsResult(ListLoggerDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListResourceDefinitionsResponse&gt; ListResourceDefinitions(ListResourceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of resource definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListResourceDefinitions(new ListResourceDefinitionsRequest());
    // TODO: Handle 'response' of type ListResourceDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListResourceDefinitionsAsResult(new ListResourceDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListResourceDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListResourceDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListResourceDefinitionsResponse](src/AmazonIotGreengrass/Models/ListResourceDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListResourceDefinitionsResponse, RawError&gt;&gt; ListResourceDefinitionsAsResult(ListResourceDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionDefinitionsResponse&gt; ListSubscriptionDefinitions(ListSubscriptionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of subscription definitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ListSubscriptionDefinitions(new ListSubscriptionDefinitionsRequest());
    // TODO: Handle 'response' of type ListSubscriptionDefinitionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ListSubscriptionDefinitionsAsResult(new ListSubscriptionDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSubscriptionDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionDefinitionsRequest](src/AmazonIotGreengrass/Requests/Greengrass/ListSubscriptionDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionDefinitionsResponse](src/AmazonIotGreengrass/Models/ListSubscriptionDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonIotGreengrass/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSubscriptionDefinitionsResponse, RawError&gt;&gt; ListSubscriptionDefinitionsAsResult(ListSubscriptionDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResolveComponentCandidatesResponse&gt; ResolveComponentCandidates(ResolveComponentCandidatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of components that meet the component, version, and platform requirements of a deployment. Greengrass core devices call this operation when they receive a deployment to identify the components to install. This operation identifies components that meet all dependency requirements for a deployment. If the requirements conflict, then this operation returns an error and the deployment fails. For example, this occurs if component A requires version >2.0.0 and component B requires version of a component dependency. When you specify the component candidates to resolve, IoT Greengrass compares each component's digest from the core device with the component's digest in the Amazon Web Services Cloud. If the digests don't match, then IoT Greengrass specifies to use the version from the Amazon Web Services Cloud. To use this operation, you must use the data plane API endpoint and authenticate with an IoT device certificate. For more information, see IoT Greengrass endpoints and quotas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.ResolveComponentCandidates(new ResolveComponentCandidatesRequest());
    // TODO: Handle 'response' of type ResolveComponentCandidatesResponse
}
catch (ApiException<ResolveComponentCandidatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.ResolveComponentCandidatesAsResult(new ResolveComponentCandidatesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResolveComponentCandidatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResolveComponentCandidatesRequest](src/AmazonIotGreengrass/Requests/Greengrass/ResolveComponentCandidatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResolveComponentCandidatesResponse](src/AmazonIotGreengrass/Models/ResolveComponentCandidatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ResolveComponentCandidatesError](src/AmazonIotGreengrass/Errors/ResolveComponentCandidatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResolveComponentCandidatesResponse, ResolveComponentCandidatesError&gt;&gt; ResolveComponentCandidatesAsResult(ResolveComponentCandidatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartBulkDeploymentResponse&gt; StartBulkDeployment(StartBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deploys multiple groups in one operation. This action starts the bulk deployment of a specified set of group versions. Each group version deployment will be triggered with an adaptive rate that has a fixed upper limit. We recommend that you include an ''X-Amzn-Client-Token'' token in every ''StartBulkDeployment'' request. These requests are idempotent with respect to the token and the request parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.StartBulkDeployment(new StartBulkDeploymentRequest());
    // TODO: Handle 'response' of type StartBulkDeploymentResponse
}
catch (ApiException<StartBulkDeploymentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.StartBulkDeploymentAsResult(new StartBulkDeploymentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartBulkDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBulkDeploymentRequest](src/AmazonIotGreengrass/Requests/Greengrass/StartBulkDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartBulkDeploymentResponse](src/AmazonIotGreengrass/Models/StartBulkDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[StartBulkDeploymentError](src/AmazonIotGreengrass/Errors/StartBulkDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartBulkDeploymentResponse, StartBulkDeploymentError&gt;&gt; StartBulkDeploymentAsResult(StartBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectivityInfoResponse&gt; UpdateConnectivityInfo(UpdateConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates connectivity information for a Greengrass core device. Connectivity information includes endpoints and ports where client devices can connect to an MQTT broker on the core device. When a client device calls the IoT Greengrass discovery API, IoT Greengrass returns connectivity information for all of the core devices where the client device can connect. For more information, see Connect client devices to core devices in the IoT Greengrass Version 2 Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateConnectivityInfo(new UpdateConnectivityInfoRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConnectivityInfoResponse
}
catch (ApiException<UpdateConnectivityInfoError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateConnectivityInfoAsResult(new UpdateConnectivityInfoRequest
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectivityInfoResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectivityInfoRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectivityInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectivityInfoResponse](src/AmazonIotGreengrass/Models/UpdateConnectivityInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectivityInfoError](src/AmazonIotGreengrass/Errors/UpdateConnectivityInfoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectivityInfoResponse, UpdateConnectivityInfoError&gt;&gt; UpdateConnectivityInfoAsResult(UpdateConnectivityInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GreengrassUpdateConnectivityInfoResponse&gt; UpdateConnectivityInfo1(UpdateConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the connectivity information for the core. Any devices that belong to the group which has this core will receive this information in order to find the location of the core and connect to it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateConnectivityInfo1(new UpdateConnectivityInfo1Request
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type GreengrassUpdateConnectivityInfoResponse
}
catch (ApiException<UpdateConnectivityInfo1Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateConnectivityInfo1AsResult(new UpdateConnectivityInfo1Request
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GreengrassUpdateConnectivityInfoResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectivityInfo1Request](src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectivityInfo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GreengrassUpdateConnectivityInfoResponse](src/AmazonIotGreengrass/Models/GreengrassUpdateConnectivityInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectivityInfo1Error](src/AmazonIotGreengrass/Errors/UpdateConnectivityInfo1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GreengrassUpdateConnectivityInfoResponse, UpdateConnectivityInfo1Error&gt;&gt; UpdateConnectivityInfo1AsResult(UpdateConnectivityInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateConnectorDefinition(UpdateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a connector definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateConnectorDefinition(new UpdateConnectorDefinitionRequest
    {
        ConnectorDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateConnectorDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateConnectorDefinitionAsResult(new UpdateConnectorDefinitionRequest
{
    ConnectorDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectorDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateConnectorDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorDefinitionError](src/AmazonIotGreengrass/Errors/UpdateConnectorDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateConnectorDefinitionError&gt;&gt; UpdateConnectorDefinitionAsResult(UpdateConnectorDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateCoreDefinition(UpdateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a core definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateCoreDefinition(new UpdateCoreDefinitionRequest
    {
        CoreDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateCoreDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateCoreDefinitionAsResult(new UpdateCoreDefinitionRequest
{
    CoreDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCoreDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateCoreDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateCoreDefinitionError](src/AmazonIotGreengrass/Errors/UpdateCoreDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateCoreDefinitionError&gt;&gt; UpdateCoreDefinitionAsResult(UpdateCoreDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDeviceDefinition(UpdateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a device definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateDeviceDefinition(new UpdateDeviceDefinitionRequest
    {
        DeviceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDeviceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateDeviceDefinitionAsResult(new UpdateDeviceDefinitionRequest
{
    DeviceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeviceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateDeviceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateDeviceDefinitionError](src/AmazonIotGreengrass/Errors/UpdateDeviceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateDeviceDefinitionError&gt;&gt; UpdateDeviceDefinitionAsResult(UpdateDeviceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFunctionDefinition(UpdateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Lambda function definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateFunctionDefinition(new UpdateFunctionDefinitionRequest
    {
        FunctionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFunctionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateFunctionDefinitionAsResult(new UpdateFunctionDefinitionRequest
{
    FunctionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFunctionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateFunctionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateFunctionDefinitionError](src/AmazonIotGreengrass/Errors/UpdateFunctionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateFunctionDefinitionError&gt;&gt; UpdateFunctionDefinitionAsResult(UpdateFunctionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateGroup(new UpdateGroupRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateGroupAsResult(new UpdateGroupRequest { GroupId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/AmazonIotGreengrass/Errors/UpdateGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateGroupError&gt;&gt; UpdateGroupAsResult(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLoggerDefinition(UpdateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a logger definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateLoggerDefinition(new UpdateLoggerDefinitionRequest
    {
        LoggerDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLoggerDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateLoggerDefinitionAsResult(new UpdateLoggerDefinitionRequest
{
    LoggerDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLoggerDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateLoggerDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateLoggerDefinitionError](src/AmazonIotGreengrass/Errors/UpdateLoggerDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLoggerDefinitionError&gt;&gt; UpdateLoggerDefinitionAsResult(UpdateLoggerDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateResourceDefinition(UpdateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a resource definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateResourceDefinition(new UpdateResourceDefinitionRequest
    {
        ResourceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateResourceDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateResourceDefinitionAsResult(new UpdateResourceDefinitionRequest
{
    ResourceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourceDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateResourceDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateResourceDefinitionError](src/AmazonIotGreengrass/Errors/UpdateResourceDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateResourceDefinitionError&gt;&gt; UpdateResourceDefinitionAsResult(UpdateResourceDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateSubscriptionDefinition(UpdateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a subscription definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Greengrass.UpdateSubscriptionDefinition(new UpdateSubscriptionDefinitionRequest
    {
        SubscriptionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateSubscriptionDefinitionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Greengrass.UpdateSubscriptionDefinitionAsResult(new UpdateSubscriptionDefinitionRequest
{
    SubscriptionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionDefinitionRequest](src/AmazonIotGreengrass/Requests/Greengrass/UpdateSubscriptionDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateSubscriptionDefinitionError](src/AmazonIotGreengrass/Errors/UpdateSubscriptionDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateSubscriptionDefinitionError&gt;&gt; UpdateSubscriptionDefinitionAsResult(UpdateSubscriptionDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonIotGreengrass/Api/Operations.cs)

<details>
<summary><code>Task&lt;GetBulkDeploymentStatusResponse&gt; GetBulkDeploymentStatus(GetBulkDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of a bulk deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetBulkDeploymentStatus(new GetBulkDeploymentStatusRequest
    {
        BulkDeploymentId = "some example string",
    });
    // TODO: Handle 'response' of type GetBulkDeploymentStatusResponse
}
catch (ApiException<GetBulkDeploymentStatusError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetBulkDeploymentStatusAsResult(new GetBulkDeploymentStatusRequest
{
    BulkDeploymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBulkDeploymentStatusResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBulkDeploymentStatusRequest](src/AmazonIotGreengrass/Requests/Operations/GetBulkDeploymentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBulkDeploymentStatusResponse](src/AmazonIotGreengrass/Models/GetBulkDeploymentStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetBulkDeploymentStatusError](src/AmazonIotGreengrass/Errors/GetBulkDeploymentStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBulkDeploymentStatusResponse, GetBulkDeploymentStatusError&gt;&gt; GetBulkDeploymentStatusAsResult(GetBulkDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeploymentStatusResponse&gt; GetDeploymentStatus(GetDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of a deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDeploymentStatus(new GetDeploymentStatusRequest
    {
        DeploymentId = "some example string",
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type GetDeploymentStatusResponse
}
catch (ApiException<GetDeploymentStatusError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDeploymentStatusAsResult(new GetDeploymentStatusRequest
{
    DeploymentId = "some example string",
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDeploymentStatusResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentStatusRequest](src/AmazonIotGreengrass/Requests/Operations/GetDeploymentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeploymentStatusResponse](src/AmazonIotGreengrass/Models/GetDeploymentStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentStatusError](src/AmazonIotGreengrass/Errors/GetDeploymentStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDeploymentStatusResponse, GetDeploymentStatusError&gt;&gt; GetDeploymentStatusAsResult(GetDeploymentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetThingRuntimeConfigurationResponse&gt; GetThingRuntimeConfiguration(GetThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the runtime configuration of a thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetThingRuntimeConfiguration(new GetThingRuntimeConfigurationRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type GetThingRuntimeConfigurationResponse
}
catch (ApiException<GetThingRuntimeConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetThingRuntimeConfigurationAsResult(new GetThingRuntimeConfigurationRequest
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetThingRuntimeConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThingRuntimeConfigurationRequest](src/AmazonIotGreengrass/Requests/Operations/GetThingRuntimeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetThingRuntimeConfigurationResponse](src/AmazonIotGreengrass/Models/GetThingRuntimeConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetThingRuntimeConfigurationError](src/AmazonIotGreengrass/Errors/GetThingRuntimeConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetThingRuntimeConfigurationResponse, GetThingRuntimeConfigurationError&gt;&gt; GetThingRuntimeConfigurationAsResult(GetThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBulkDeploymentDetailedReportsResponse&gt; ListBulkDeploymentDetailedReports(ListBulkDeploymentDetailedReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a paginated list of the deployments that have been started in a bulk deployment operation, and their current deployment status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListBulkDeploymentDetailedReports(
        new ListBulkDeploymentDetailedReportsRequest { BulkDeploymentId = "some example string" });
    // TODO: Handle 'response' of type ListBulkDeploymentDetailedReportsResponse
}
catch (ApiException<ListBulkDeploymentDetailedReportsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListBulkDeploymentDetailedReportsAsResult(
    new ListBulkDeploymentDetailedReportsRequest { BulkDeploymentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBulkDeploymentDetailedReportsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBulkDeploymentDetailedReportsRequest](src/AmazonIotGreengrass/Requests/Operations/ListBulkDeploymentDetailedReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBulkDeploymentDetailedReportsResponse](src/AmazonIotGreengrass/Models/ListBulkDeploymentDetailedReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListBulkDeploymentDetailedReportsError](src/AmazonIotGreengrass/Errors/ListBulkDeploymentDetailedReportsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBulkDeploymentDetailedReportsResponse, ListBulkDeploymentDetailedReportsError&gt;&gt; ListBulkDeploymentDetailedReportsAsResult(ListBulkDeploymentDetailedReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetDeploymentsResponse&gt; ResetDeployments(ResetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets a group's deployments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ResetDeployments(new ResetDeploymentsRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ResetDeploymentsResponse
}
catch (ApiException<ResetDeploymentsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ResetDeploymentsAsResult(new ResetDeploymentsRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResetDeploymentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetDeploymentsRequest](src/AmazonIotGreengrass/Requests/Operations/ResetDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetDeploymentsResponse](src/AmazonIotGreengrass/Models/ResetDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ResetDeploymentsError](src/AmazonIotGreengrass/Errors/ResetDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResetDeploymentsResponse, ResetDeploymentsError&gt;&gt; ResetDeploymentsAsResult(ResetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopBulkDeployment(StopBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the execution of a bulk deployment. This action returns a status of ''Stopping'' until the deployment is stopped. You cannot start a new bulk deployment while a previous deployment is in the ''Stopping'' state. This action doesn't rollback completed deployments or cancel pending deployments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopBulkDeployment(new StopBulkDeploymentRequest
    {
        BulkDeploymentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopBulkDeploymentError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopBulkDeploymentAsResult(new StopBulkDeploymentRequest
{
    BulkDeploymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopBulkDeploymentRequest](src/AmazonIotGreengrass/Requests/Operations/StopBulkDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[StopBulkDeploymentError](src/AmazonIotGreengrass/Errors/StopBulkDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopBulkDeploymentError&gt;&gt; StopBulkDeploymentAsResult(StopBulkDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThingRuntimeConfiguration(UpdateThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the runtime configuration of a thing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateThingRuntimeConfiguration(new UpdateThingRuntimeConfigurationRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingRuntimeConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateThingRuntimeConfigurationAsResult(new UpdateThingRuntimeConfigurationRequest
{
    ThingName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingRuntimeConfigurationRequest](src/AmazonIotGreengrass/Requests/Operations/UpdateThingRuntimeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UpdateThingRuntimeConfigurationError](src/AmazonIotGreengrass/Errors/UpdateThingRuntimeConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateThingRuntimeConfigurationError&gt;&gt; UpdateThingRuntimeConfigurationAsResult(UpdateThingRuntimeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Role

> Source: [Role](src/AmazonIotGreengrass/Api/Role.cs)

<details>
<summary><code>Task&lt;AssociateRoleToGroupResponse&gt; AssociateRoleToGroup(AssociateRoleToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a role with a group. Your Greengrass core will use the role to access AWS cloud services. The role's permissions should allow Greengrass core Lambda functions to perform actions against the cloud.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.AssociateRoleToGroup(new AssociateRoleToGroupRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type AssociateRoleToGroupResponse
}
catch (ApiException<AssociateRoleToGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Role.AssociateRoleToGroupAsResult(new AssociateRoleToGroupRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateRoleToGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateRoleToGroupRequest](src/AmazonIotGreengrass/Requests/Role/AssociateRoleToGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateRoleToGroupResponse](src/AmazonIotGreengrass/Models/AssociateRoleToGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[AssociateRoleToGroupError](src/AmazonIotGreengrass/Errors/AssociateRoleToGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateRoleToGroupResponse, AssociateRoleToGroupError&gt;&gt; AssociateRoleToGroupAsResult(AssociateRoleToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateRoleFromGroupResponse&gt; DisassociateRoleFromGroup(DisassociateRoleFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the role from a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.DisassociateRoleFromGroup(new DisassociateRoleFromGroupRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type DisassociateRoleFromGroupResponse
}
catch (ApiException<DisassociateRoleFromGroupError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Role.DisassociateRoleFromGroupAsResult(new DisassociateRoleFromGroupRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateRoleFromGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateRoleFromGroupRequest](src/AmazonIotGreengrass/Requests/Role/DisassociateRoleFromGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateRoleFromGroupResponse](src/AmazonIotGreengrass/Models/DisassociateRoleFromGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[DisassociateRoleFromGroupError](src/AmazonIotGreengrass/Errors/DisassociateRoleFromGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateRoleFromGroupResponse, DisassociateRoleFromGroupError&gt;&gt; DisassociateRoleFromGroupAsResult(DisassociateRoleFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssociatedRoleResponse&gt; GetAssociatedRole(GetAssociatedRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the role associated with a particular group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Role.GetAssociatedRole(new GetAssociatedRoleRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type GetAssociatedRoleResponse
}
catch (ApiException<GetAssociatedRoleError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Role.GetAssociatedRoleAsResult(new GetAssociatedRoleRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAssociatedRoleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssociatedRoleRequest](src/AmazonIotGreengrass/Requests/Role/GetAssociatedRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssociatedRoleResponse](src/AmazonIotGreengrass/Models/GetAssociatedRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetAssociatedRoleError](src/AmazonIotGreengrass/Errors/GetAssociatedRoleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAssociatedRoleResponse, GetAssociatedRoleError&gt;&gt; GetAssociatedRoleAsResult(GetAssociatedRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIotGreengrass/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of tags for an IoT Greengrass resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonIotGreengrass/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIotGreengrass/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIotGreengrass/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GreengrassListTagsForResourceResponse&gt; ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of resource tags for a resource arn.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource1(new ListTagsForResource1Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GreengrassListTagsForResourceResponse
}
catch (ApiException<ListTagsForResource1Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResource1AsResult(new ListTagsForResource1Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GreengrassListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource1Request](src/AmazonIotGreengrass/Requests/Tags/ListTagsForResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GreengrassListTagsForResourceResponse](src/AmazonIotGreengrass/Models/GreengrassListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource1Error](src/AmazonIotGreengrass/Errors/ListTagsForResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GreengrassListTagsForResourceResponse, ListTagsForResource1Error&gt;&gt; ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to an IoT Greengrass resource. If a tag already exists for the resource, this operation updates the tag's value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIotGreengrass/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIotGreengrass/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to a Greengrass resource. Valid resources are 'Group', 'ConnectorDefinition', 'CoreDefinition', 'DeviceDefinition', 'FunctionDefinition', 'LoggerDefinition', 'SubscriptionDefinition', 'ResourceDefinition', and 'BulkDeployment'.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource1(new TagResource1Request { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResource1Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResource1AsResult(new TagResource1Request { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource1Request](src/AmazonIotGreengrass/Requests/Tags/TagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[TagResource1Error](src/AmazonIotGreengrass/Errors/TagResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, TagResource1Error&gt;&gt; TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from an IoT Greengrass resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIotGreengrass/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIotGreengrass/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource1(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove resource tags from a Greengrass Resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource1(new UntagResource1Request
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResource1Error> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResource1AsResult(new UntagResource1Request
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource1Request](src/AmazonIotGreengrass/Requests/Tags/UntagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[UntagResource1Error](src/AmazonIotGreengrass/Errors/UntagResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UntagResource1Error&gt;&gt; UntagResource1AsResult(UntagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Versions

> Source: [Versions](src/AmazonIotGreengrass/Api/Versions.cs)

<details>
<summary><code>Task&lt;CreateConnectorDefinitionVersionResponse&gt; CreateConnectorDefinitionVersion(CreateConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a connector definition which has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateConnectorDefinitionVersion(new CreateConnectorDefinitionVersionRequest
    {
        ConnectorDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateConnectorDefinitionVersionResponse
}
catch (ApiException<CreateConnectorDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateConnectorDefinitionVersionAsResult(new CreateConnectorDefinitionVersionRequest
{
    ConnectorDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectorDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectorDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateConnectorDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectorDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateConnectorDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateConnectorDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectorDefinitionVersionResponse, CreateConnectorDefinitionVersionError&gt;&gt; CreateConnectorDefinitionVersionAsResult(CreateConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCoreDefinitionVersionResponse&gt; CreateCoreDefinitionVersion(CreateCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a core definition that has already been defined. Greengrass groups must each contain exactly one Greengrass core.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateCoreDefinitionVersion(new CreateCoreDefinitionVersionRequest
    {
        CoreDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateCoreDefinitionVersionResponse
}
catch (ApiException<CreateCoreDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateCoreDefinitionVersionAsResult(new CreateCoreDefinitionVersionRequest
{
    CoreDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCoreDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCoreDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateCoreDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCoreDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateCoreDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateCoreDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateCoreDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCoreDefinitionVersionResponse, CreateCoreDefinitionVersionError&gt;&gt; CreateCoreDefinitionVersionAsResult(CreateCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDeviceDefinitionVersionResponse&gt; CreateDeviceDefinitionVersion(CreateDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a device definition that has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateDeviceDefinitionVersion(new CreateDeviceDefinitionVersionRequest
    {
        DeviceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDeviceDefinitionVersionResponse
}
catch (ApiException<CreateDeviceDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateDeviceDefinitionVersionAsResult(new CreateDeviceDefinitionVersionRequest
{
    DeviceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeviceDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeviceDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateDeviceDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeviceDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateDeviceDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateDeviceDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateDeviceDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeviceDefinitionVersionResponse, CreateDeviceDefinitionVersionError&gt;&gt; CreateDeviceDefinitionVersionAsResult(CreateDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFunctionDefinitionVersionResponse&gt; CreateFunctionDefinitionVersion(CreateFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a Lambda function definition that has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateFunctionDefinitionVersion(new CreateFunctionDefinitionVersionRequest
    {
        FunctionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateFunctionDefinitionVersionResponse
}
catch (ApiException<CreateFunctionDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateFunctionDefinitionVersionAsResult(new CreateFunctionDefinitionVersionRequest
{
    FunctionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFunctionDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFunctionDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateFunctionDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFunctionDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateFunctionDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateFunctionDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateFunctionDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFunctionDefinitionVersionResponse, CreateFunctionDefinitionVersionError&gt;&gt; CreateFunctionDefinitionVersionAsResult(CreateFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateGroupVersionResponse&gt; CreateGroupVersion(CreateGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a group which has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateGroupVersion(new CreateGroupVersionRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type CreateGroupVersionResponse
}
catch (ApiException<CreateGroupVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateGroupVersionAsResult(new CreateGroupVersionRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGroupVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateGroupVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupVersionResponse](src/AmazonIotGreengrass/Models/CreateGroupVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateGroupVersionError](src/AmazonIotGreengrass/Errors/CreateGroupVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGroupVersionResponse, CreateGroupVersionError&gt;&gt; CreateGroupVersionAsResult(CreateGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLoggerDefinitionVersionResponse&gt; CreateLoggerDefinitionVersion(CreateLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a logger definition that has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateLoggerDefinitionVersion(new CreateLoggerDefinitionVersionRequest
    {
        LoggerDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateLoggerDefinitionVersionResponse
}
catch (ApiException<CreateLoggerDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateLoggerDefinitionVersionAsResult(new CreateLoggerDefinitionVersionRequest
{
    LoggerDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLoggerDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLoggerDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateLoggerDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLoggerDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateLoggerDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateLoggerDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateLoggerDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLoggerDefinitionVersionResponse, CreateLoggerDefinitionVersionError&gt;&gt; CreateLoggerDefinitionVersionAsResult(CreateLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateResourceDefinitionVersionResponse&gt; CreateResourceDefinitionVersion(CreateResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a resource definition that has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateResourceDefinitionVersion(new CreateResourceDefinitionVersionRequest
    {
        ResourceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateResourceDefinitionVersionResponse
}
catch (ApiException<CreateResourceDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateResourceDefinitionVersionAsResult(new CreateResourceDefinitionVersionRequest
{
    ResourceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateResourceDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResourceDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateResourceDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateResourceDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateResourceDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateResourceDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateResourceDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateResourceDefinitionVersionResponse, CreateResourceDefinitionVersionError&gt;&gt; CreateResourceDefinitionVersionAsResult(CreateResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSubscriptionDefinitionVersionResponse&gt; CreateSubscriptionDefinitionVersion(CreateSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of a subscription definition which has already been defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateSubscriptionDefinitionVersion(
        new CreateSubscriptionDefinitionVersionRequest { SubscriptionDefinitionId = "some example string" });
    // TODO: Handle 'response' of type CreateSubscriptionDefinitionVersionResponse
}
catch (ApiException<CreateSubscriptionDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.CreateSubscriptionDefinitionVersionAsResult(
    new CreateSubscriptionDefinitionVersionRequest { SubscriptionDefinitionId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSubscriptionDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubscriptionDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/CreateSubscriptionDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSubscriptionDefinitionVersionResponse](src/AmazonIotGreengrass/Models/CreateSubscriptionDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[CreateSubscriptionDefinitionVersionError](src/AmazonIotGreengrass/Errors/CreateSubscriptionDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSubscriptionDefinitionVersionResponse, CreateSubscriptionDefinitionVersionError&gt;&gt; CreateSubscriptionDefinitionVersionAsResult(CreateSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConnectorDefinitionVersionResponse&gt; GetConnectorDefinitionVersion(GetConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a connector definition version, including the connectors that the version contains. Connectors are prebuilt modules that interact with local infrastructure, device protocols, AWS, and other cloud services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetConnectorDefinitionVersion(new GetConnectorDefinitionVersionRequest
    {
        ConnectorDefinitionId = "some example string",
        ConnectorDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectorDefinitionVersionResponse
}
catch (ApiException<GetConnectorDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetConnectorDefinitionVersionAsResult(new GetConnectorDefinitionVersionRequest
{
    ConnectorDefinitionId = "some example string",
    ConnectorDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetConnectorDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectorDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetConnectorDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectorDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetConnectorDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetConnectorDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetConnectorDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetConnectorDefinitionVersionResponse, GetConnectorDefinitionVersionError&gt;&gt; GetConnectorDefinitionVersionAsResult(GetConnectorDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoreDefinitionVersionResponse&gt; GetCoreDefinitionVersion(GetCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a core definition version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetCoreDefinitionVersion(new GetCoreDefinitionVersionRequest
    {
        CoreDefinitionId = "some example string",
        CoreDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetCoreDefinitionVersionResponse
}
catch (ApiException<GetCoreDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetCoreDefinitionVersionAsResult(new GetCoreDefinitionVersionRequest
{
    CoreDefinitionId = "some example string",
    CoreDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCoreDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoreDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetCoreDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoreDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetCoreDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetCoreDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetCoreDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCoreDefinitionVersionResponse, GetCoreDefinitionVersionError&gt;&gt; GetCoreDefinitionVersionAsResult(GetCoreDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeviceDefinitionVersionResponse&gt; GetDeviceDefinitionVersion(GetDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a device definition version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetDeviceDefinitionVersion(new GetDeviceDefinitionVersionRequest
    {
        DeviceDefinitionId = "some example string",
        DeviceDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetDeviceDefinitionVersionResponse
}
catch (ApiException<GetDeviceDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetDeviceDefinitionVersionAsResult(new GetDeviceDefinitionVersionRequest
{
    DeviceDefinitionId = "some example string",
    DeviceDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDeviceDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeviceDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetDeviceDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeviceDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetDeviceDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetDeviceDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetDeviceDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDeviceDefinitionVersionResponse, GetDeviceDefinitionVersionError&gt;&gt; GetDeviceDefinitionVersionAsResult(GetDeviceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFunctionDefinitionVersionResponse&gt; GetFunctionDefinitionVersion(GetFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a Lambda function definition version, including which Lambda functions are included in the version and their configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetFunctionDefinitionVersion(new GetFunctionDefinitionVersionRequest
    {
        FunctionDefinitionId = "some example string",
        FunctionDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetFunctionDefinitionVersionResponse
}
catch (ApiException<GetFunctionDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetFunctionDefinitionVersionAsResult(new GetFunctionDefinitionVersionRequest
{
    FunctionDefinitionId = "some example string",
    FunctionDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFunctionDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFunctionDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetFunctionDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFunctionDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetFunctionDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetFunctionDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetFunctionDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFunctionDefinitionVersionResponse, GetFunctionDefinitionVersionError&gt;&gt; GetFunctionDefinitionVersionAsResult(GetFunctionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupVersionResponse&gt; GetGroupVersion(GetGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a group version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetGroupVersion(new GetGroupVersionRequest
    {
        GroupId = "some example string",
        GroupVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetGroupVersionResponse
}
catch (ApiException<GetGroupVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetGroupVersionAsResult(new GetGroupVersionRequest
{
    GroupId = "some example string",
    GroupVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGroupVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetGroupVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupVersionResponse](src/AmazonIotGreengrass/Models/GetGroupVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetGroupVersionError](src/AmazonIotGreengrass/Errors/GetGroupVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGroupVersionResponse, GetGroupVersionError&gt;&gt; GetGroupVersionAsResult(GetGroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLoggerDefinitionVersionResponse&gt; GetLoggerDefinitionVersion(GetLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a logger definition version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetLoggerDefinitionVersion(new GetLoggerDefinitionVersionRequest
    {
        LoggerDefinitionId = "some example string",
        LoggerDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetLoggerDefinitionVersionResponse
}
catch (ApiException<GetLoggerDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetLoggerDefinitionVersionAsResult(new GetLoggerDefinitionVersionRequest
{
    LoggerDefinitionId = "some example string",
    LoggerDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLoggerDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoggerDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetLoggerDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLoggerDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetLoggerDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetLoggerDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetLoggerDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLoggerDefinitionVersionResponse, GetLoggerDefinitionVersionError&gt;&gt; GetLoggerDefinitionVersionAsResult(GetLoggerDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceDefinitionVersionResponse&gt; GetResourceDefinitionVersion(GetResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a resource definition version, including which resources are included in the version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetResourceDefinitionVersion(new GetResourceDefinitionVersionRequest
    {
        ResourceDefinitionId = "some example string",
        ResourceDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetResourceDefinitionVersionResponse
}
catch (ApiException<GetResourceDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetResourceDefinitionVersionAsResult(new GetResourceDefinitionVersionRequest
{
    ResourceDefinitionId = "some example string",
    ResourceDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourceDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetResourceDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetResourceDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetResourceDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetResourceDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourceDefinitionVersionResponse, GetResourceDefinitionVersionError&gt;&gt; GetResourceDefinitionVersionAsResult(GetResourceDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionDefinitionVersionResponse&gt; GetSubscriptionDefinitionVersion(GetSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a subscription definition version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetSubscriptionDefinitionVersion(new GetSubscriptionDefinitionVersionRequest
    {
        SubscriptionDefinitionId = "some example string",
        SubscriptionDefinitionVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionDefinitionVersionResponse
}
catch (ApiException<GetSubscriptionDefinitionVersionError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.GetSubscriptionDefinitionVersionAsResult(new GetSubscriptionDefinitionVersionRequest
{
    SubscriptionDefinitionId = "some example string",
    SubscriptionDefinitionVersionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSubscriptionDefinitionVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionDefinitionVersionRequest](src/AmazonIotGreengrass/Requests/Versions/GetSubscriptionDefinitionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionDefinitionVersionResponse](src/AmazonIotGreengrass/Models/GetSubscriptionDefinitionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionDefinitionVersionError](src/AmazonIotGreengrass/Errors/GetSubscriptionDefinitionVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSubscriptionDefinitionVersionResponse, GetSubscriptionDefinitionVersionError&gt;&gt; GetSubscriptionDefinitionVersionAsResult(GetSubscriptionDefinitionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListComponentVersionsResponse&gt; ListComponentVersions2(ListComponentVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of all versions for a component. Greater versions are listed first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListComponentVersions2(new ListComponentVersions2Request
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type ListComponentVersionsResponse
}
catch (ApiException<ListComponentVersions2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListComponentVersions2AsResult(new ListComponentVersions2Request
{
    Arn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListComponentVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComponentVersions2Request](src/AmazonIotGreengrass/Requests/Versions/ListComponentVersions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListComponentVersionsResponse](src/AmazonIotGreengrass/Models/ListComponentVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListComponentVersions2Error](src/AmazonIotGreengrass/Errors/ListComponentVersions2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListComponentVersionsResponse, ListComponentVersions2Error&gt;&gt; ListComponentVersions2AsResult(ListComponentVersions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorDefinitionVersionsResponse&gt; ListConnectorDefinitionVersions(ListConnectorDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a connector definition, which are containers for connectors. Connectors run on the Greengrass core and contain built-in integration with local infrastructure, device protocols, AWS, and other cloud services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListConnectorDefinitionVersions(new ListConnectorDefinitionVersionsRequest
    {
        ConnectorDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListConnectorDefinitionVersionsResponse
}
catch (ApiException<ListConnectorDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListConnectorDefinitionVersionsAsResult(new ListConnectorDefinitionVersionsRequest
{
    ConnectorDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListConnectorDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListConnectorDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListConnectorDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListConnectorDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorDefinitionVersionsResponse, ListConnectorDefinitionVersionsError&gt;&gt; ListConnectorDefinitionVersionsAsResult(ListConnectorDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCoreDefinitionVersionsResponse&gt; ListCoreDefinitionVersions(ListCoreDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a core definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListCoreDefinitionVersions(new ListCoreDefinitionVersionsRequest
    {
        CoreDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListCoreDefinitionVersionsResponse
}
catch (ApiException<ListCoreDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListCoreDefinitionVersionsAsResult(new ListCoreDefinitionVersionsRequest
{
    CoreDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCoreDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCoreDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListCoreDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCoreDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListCoreDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListCoreDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListCoreDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCoreDefinitionVersionsResponse, ListCoreDefinitionVersionsError&gt;&gt; ListCoreDefinitionVersionsAsResult(ListCoreDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDeviceDefinitionVersionsResponse&gt; ListDeviceDefinitionVersions(ListDeviceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a device definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListDeviceDefinitionVersions(new ListDeviceDefinitionVersionsRequest
    {
        DeviceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListDeviceDefinitionVersionsResponse
}
catch (ApiException<ListDeviceDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListDeviceDefinitionVersionsAsResult(new ListDeviceDefinitionVersionsRequest
{
    DeviceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDeviceDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeviceDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListDeviceDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDeviceDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListDeviceDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListDeviceDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListDeviceDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDeviceDefinitionVersionsResponse, ListDeviceDefinitionVersionsError&gt;&gt; ListDeviceDefinitionVersionsAsResult(ListDeviceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFunctionDefinitionVersionsResponse&gt; ListFunctionDefinitionVersions(ListFunctionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a Lambda function definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListFunctionDefinitionVersions(new ListFunctionDefinitionVersionsRequest
    {
        FunctionDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListFunctionDefinitionVersionsResponse
}
catch (ApiException<ListFunctionDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListFunctionDefinitionVersionsAsResult(new ListFunctionDefinitionVersionsRequest
{
    FunctionDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFunctionDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFunctionDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListFunctionDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFunctionDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListFunctionDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListFunctionDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListFunctionDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFunctionDefinitionVersionsResponse, ListFunctionDefinitionVersionsError&gt;&gt; ListFunctionDefinitionVersionsAsResult(ListFunctionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupVersionsResponse&gt; ListGroupVersions(ListGroupVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListGroupVersions(new ListGroupVersionsRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ListGroupVersionsResponse
}
catch (ApiException<ListGroupVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListGroupVersionsAsResult(new ListGroupVersionsRequest
{
    GroupId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListGroupVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupVersionsResponse](src/AmazonIotGreengrass/Models/ListGroupVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListGroupVersionsError](src/AmazonIotGreengrass/Errors/ListGroupVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupVersionsResponse, ListGroupVersionsError&gt;&gt; ListGroupVersionsAsResult(ListGroupVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLoggerDefinitionVersionsResponse&gt; ListLoggerDefinitionVersions(ListLoggerDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a logger definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListLoggerDefinitionVersions(new ListLoggerDefinitionVersionsRequest
    {
        LoggerDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListLoggerDefinitionVersionsResponse
}
catch (ApiException<ListLoggerDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListLoggerDefinitionVersionsAsResult(new ListLoggerDefinitionVersionsRequest
{
    LoggerDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLoggerDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLoggerDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListLoggerDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLoggerDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListLoggerDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListLoggerDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListLoggerDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLoggerDefinitionVersionsResponse, ListLoggerDefinitionVersionsError&gt;&gt; ListLoggerDefinitionVersionsAsResult(ListLoggerDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListResourceDefinitionVersionsResponse&gt; ListResourceDefinitionVersions(ListResourceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a resource definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListResourceDefinitionVersions(new ListResourceDefinitionVersionsRequest
    {
        ResourceDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type ListResourceDefinitionVersionsResponse
}
catch (ApiException<ListResourceDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListResourceDefinitionVersionsAsResult(new ListResourceDefinitionVersionsRequest
{
    ResourceDefinitionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListResourceDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListResourceDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListResourceDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListResourceDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListResourceDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListResourceDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListResourceDefinitionVersionsResponse, ListResourceDefinitionVersionsError&gt;&gt; ListResourceDefinitionVersionsAsResult(ListResourceDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSubscriptionDefinitionVersionsResponse&gt; ListSubscriptionDefinitionVersions(ListSubscriptionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a subscription definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListSubscriptionDefinitionVersions(
        new ListSubscriptionDefinitionVersionsRequest { SubscriptionDefinitionId = "some example string" });
    // TODO: Handle 'response' of type ListSubscriptionDefinitionVersionsResponse
}
catch (ApiException<ListSubscriptionDefinitionVersionsError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Versions.ListSubscriptionDefinitionVersionsAsResult(
    new ListSubscriptionDefinitionVersionsRequest { SubscriptionDefinitionId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSubscriptionDefinitionVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSubscriptionDefinitionVersionsRequest](src/AmazonIotGreengrass/Requests/Versions/ListSubscriptionDefinitionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSubscriptionDefinitionVersionsResponse](src/AmazonIotGreengrass/Models/ListSubscriptionDefinitionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotGreengrass/Core/Exceptions/ApiException.cs)&lt;[ListSubscriptionDefinitionVersionsError](src/AmazonIotGreengrass/Errors/ListSubscriptionDefinitionVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSubscriptionDefinitionVersionsResponse, ListSubscriptionDefinitionVersionsError&gt;&gt; ListSubscriptionDefinitionVersionsAsResult(ListSubscriptionDefinitionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

