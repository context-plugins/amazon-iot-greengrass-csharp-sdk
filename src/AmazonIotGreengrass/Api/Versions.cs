using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core;
using AmazonIotGreengrass.Core.Exceptions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Core.Request;
using AmazonIotGreengrass.Core.Response;
using AmazonIotGreengrass.Errors;
using AmazonIotGreengrass.Models;
using AmazonIotGreengrass.Requests.Versions;

namespace AmazonIotGreengrass.Api;

public sealed class Versions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Versions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Connector Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConnectorDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectorDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a connector definition which has already been defined.
    /// </remarks>
    public Task<CreateConnectorDefinitionVersionResponse> CreateConnectorDefinitionVersion(CreateConnectorDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/connectors/{ConnectorDefinitionId}/versions"),
            [new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectorDefinitionVersionResponse>(),
            CreateConnectorDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Connector Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateConnectorDefinitionVersionResponse"/> of <see cref="CreateConnectorDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a connector definition which has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateConnectorDefinitionVersionResponse, CreateConnectorDefinitionVersionError>> CreateConnectorDefinitionVersionAsResult(CreateConnectorDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/connectors/{ConnectorDefinitionId}/versions"),
            [new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConnectorDefinitionVersionResponse>(),
            CreateConnectorDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Core Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCoreDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCoreDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a core definition that has already been defined. Greengrass groups must each contain exactly one Greengrass core.
    /// </remarks>
    public Task<CreateCoreDefinitionVersionResponse> CreateCoreDefinitionVersion(CreateCoreDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions"),
            [new TemplateParam("CoreDefinitionId", request.CoreDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreDefinitionVersionResponse>(),
            CreateCoreDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Core Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCoreDefinitionVersionResponse"/> of <see cref="CreateCoreDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a core definition that has already been defined. Greengrass groups must each contain exactly one Greengrass core.
    /// </remarks>
    public Task<ApiResult<CreateCoreDefinitionVersionResponse, CreateCoreDefinitionVersionError>> CreateCoreDefinitionVersionAsResult(CreateCoreDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions"),
            [new TemplateParam("CoreDefinitionId", request.CoreDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCoreDefinitionVersionResponse>(),
            CreateCoreDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Device Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDeviceDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDeviceDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a device definition that has already been defined.
    /// </remarks>
    public Task<CreateDeviceDefinitionVersionResponse> CreateDeviceDefinitionVersion(CreateDeviceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions"),
            [new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeviceDefinitionVersionResponse>(),
            CreateDeviceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Device Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDeviceDefinitionVersionResponse"/> of <see cref="CreateDeviceDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a device definition that has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateDeviceDefinitionVersionResponse, CreateDeviceDefinitionVersionError>> CreateDeviceDefinitionVersionAsResult(CreateDeviceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions"),
            [new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeviceDefinitionVersionResponse>(),
            CreateDeviceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Function Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFunctionDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFunctionDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a Lambda function definition that has already been defined.
    /// </remarks>
    public Task<CreateFunctionDefinitionVersionResponse> CreateFunctionDefinitionVersion(CreateFunctionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/functions/{FunctionDefinitionId}/versions"),
            [new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFunctionDefinitionVersionResponse>(),
            CreateFunctionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Function Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFunctionDefinitionVersionResponse"/> of <see cref="CreateFunctionDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a Lambda function definition that has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateFunctionDefinitionVersionResponse, CreateFunctionDefinitionVersionError>> CreateFunctionDefinitionVersionAsResult(CreateFunctionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/functions/{FunctionDefinitionId}/versions"),
            [new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFunctionDefinitionVersionResponse>(),
            CreateFunctionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Group Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGroupVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGroupVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a group which has already been defined.
    /// </remarks>
    public Task<CreateGroupVersionResponse> CreateGroupVersion(CreateGroupVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/versions"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGroupVersionResponse>(),
            CreateGroupVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Group Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateGroupVersionResponse"/> of <see cref="CreateGroupVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a group which has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateGroupVersionResponse, CreateGroupVersionError>> CreateGroupVersionAsResult(CreateGroupVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/versions"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGroupVersionResponse>(),
            CreateGroupVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Logger Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateLoggerDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLoggerDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a logger definition that has already been defined.
    /// </remarks>
    public Task<CreateLoggerDefinitionVersionResponse> CreateLoggerDefinitionVersion(CreateLoggerDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions"),
            [new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLoggerDefinitionVersionResponse>(),
            CreateLoggerDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Logger Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateLoggerDefinitionVersionResponse"/> of <see cref="CreateLoggerDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a logger definition that has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateLoggerDefinitionVersionResponse, CreateLoggerDefinitionVersionError>> CreateLoggerDefinitionVersionAsResult(CreateLoggerDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions"),
            [new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLoggerDefinitionVersionResponse>(),
            CreateLoggerDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Resource Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateResourceDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateResourceDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a resource definition that has already been defined.
    /// </remarks>
    public Task<CreateResourceDefinitionVersionResponse> CreateResourceDefinitionVersion(CreateResourceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/resources/{ResourceDefinitionId}/versions"),
            [new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateResourceDefinitionVersionResponse>(),
            CreateResourceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Resource Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateResourceDefinitionVersionResponse"/> of <see cref="CreateResourceDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a resource definition that has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateResourceDefinitionVersionResponse, CreateResourceDefinitionVersionError>> CreateResourceDefinitionVersionAsResult(CreateResourceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/resources/{ResourceDefinitionId}/versions"),
            [new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateResourceDefinitionVersionResponse>(),
            CreateResourceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Subscription Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSubscriptionDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSubscriptionDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of a subscription definition which has already been defined.
    /// </remarks>
    public Task<CreateSubscriptionDefinitionVersionResponse> CreateSubscriptionDefinitionVersion(CreateSubscriptionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions"),
            [new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSubscriptionDefinitionVersionResponse>(),
            CreateSubscriptionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Subscription Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSubscriptionDefinitionVersionResponse"/> of <see cref="CreateSubscriptionDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Creates a version of a subscription definition which has already been defined.
    /// </remarks>
    public Task<ApiResult<CreateSubscriptionDefinitionVersionResponse, CreateSubscriptionDefinitionVersionError>> CreateSubscriptionDefinitionVersionAsResult(CreateSubscriptionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions"),
            [new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSubscriptionDefinitionVersionResponse>(),
            CreateSubscriptionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connector Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConnectorDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConnectorDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a connector definition version, including the connectors that the version contains. Connectors are prebuilt modules that interact with local infrastructure, device protocols, AWS, and other cloud services.
    /// </remarks>
    public Task<GetConnectorDefinitionVersionResponse> GetConnectorDefinitionVersion(GetConnectorDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/greengrass/definition/connectors/{ConnectorDefinitionId}/versions/{ConnectorDefinitionVersionId}"),
            [
                new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId),
                new TemplateParam("ConnectorDefinitionVersionId", request.ConnectorDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectorDefinitionVersionResponse>(),
            GetConnectorDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Connector Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetConnectorDefinitionVersionResponse"/> of <see cref="GetConnectorDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a connector definition version, including the connectors that the version contains. Connectors are prebuilt modules that interact with local infrastructure, device protocols, AWS, and other cloud services.
    /// </remarks>
    public Task<ApiResult<GetConnectorDefinitionVersionResponse, GetConnectorDefinitionVersionError>> GetConnectorDefinitionVersionAsResult(GetConnectorDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/greengrass/definition/connectors/{ConnectorDefinitionId}/versions/{ConnectorDefinitionVersionId}"),
            [
                new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId),
                new TemplateParam("ConnectorDefinitionVersionId", request.ConnectorDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConnectorDefinitionVersionResponse>(),
            GetConnectorDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCoreDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCoreDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a core definition version.
    /// </remarks>
    public Task<GetCoreDefinitionVersionResponse> GetCoreDefinitionVersion(GetCoreDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions/{CoreDefinitionVersionId}"),
            [
                new TemplateParam("CoreDefinitionId", request.CoreDefinitionId),
                new TemplateParam("CoreDefinitionVersionId", request.CoreDefinitionVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreDefinitionVersionResponse>(),
            GetCoreDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Core Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCoreDefinitionVersionResponse"/> of <see cref="GetCoreDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a core definition version.
    /// </remarks>
    public Task<ApiResult<GetCoreDefinitionVersionResponse, GetCoreDefinitionVersionError>> GetCoreDefinitionVersionAsResult(GetCoreDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions/{CoreDefinitionVersionId}"),
            [
                new TemplateParam("CoreDefinitionId", request.CoreDefinitionId),
                new TemplateParam("CoreDefinitionVersionId", request.CoreDefinitionVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCoreDefinitionVersionResponse>(),
            GetCoreDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Device Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDeviceDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDeviceDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a device definition version.
    /// </remarks>
    public Task<GetDeviceDefinitionVersionResponse> GetDeviceDefinitionVersion(GetDeviceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions/{DeviceDefinitionVersionId}"),
            [
                new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId),
                new TemplateParam("DeviceDefinitionVersionId", request.DeviceDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeviceDefinitionVersionResponse>(),
            GetDeviceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Device Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDeviceDefinitionVersionResponse"/> of <see cref="GetDeviceDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a device definition version.
    /// </remarks>
    public Task<ApiResult<GetDeviceDefinitionVersionResponse, GetDeviceDefinitionVersionError>> GetDeviceDefinitionVersionAsResult(GetDeviceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions/{DeviceDefinitionVersionId}"),
            [
                new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId),
                new TemplateParam("DeviceDefinitionVersionId", request.DeviceDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeviceDefinitionVersionResponse>(),
            GetDeviceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Function Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFunctionDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFunctionDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a Lambda function definition version, including which Lambda functions are included in the version and their configurations.
    /// </remarks>
    public Task<GetFunctionDefinitionVersionResponse> GetFunctionDefinitionVersion(GetFunctionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/greengrass/definition/functions/{FunctionDefinitionId}/versions/{FunctionDefinitionVersionId}"),
            [
                new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId),
                new TemplateParam("FunctionDefinitionVersionId", request.FunctionDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFunctionDefinitionVersionResponse>(),
            GetFunctionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Function Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFunctionDefinitionVersionResponse"/> of <see cref="GetFunctionDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a Lambda function definition version, including which Lambda functions are included in the version and their configurations.
    /// </remarks>
    public Task<ApiResult<GetFunctionDefinitionVersionResponse, GetFunctionDefinitionVersionError>> GetFunctionDefinitionVersionAsResult(GetFunctionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/greengrass/definition/functions/{FunctionDefinitionId}/versions/{FunctionDefinitionVersionId}"),
            [
                new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId),
                new TemplateParam("FunctionDefinitionVersionId", request.FunctionDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFunctionDefinitionVersionResponse>(),
            GetFunctionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGroupVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGroupVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a group version.
    /// </remarks>
    public Task<GetGroupVersionResponse> GetGroupVersion(GetGroupVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/versions/{GroupVersionId}"),
            [
                new TemplateParam("GroupId", request.GroupId),
                new TemplateParam("GroupVersionId", request.GroupVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupVersionResponse>(),
            GetGroupVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetGroupVersionResponse"/> of <see cref="GetGroupVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a group version.
    /// </remarks>
    public Task<ApiResult<GetGroupVersionResponse, GetGroupVersionError>> GetGroupVersionAsResult(GetGroupVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/versions/{GroupVersionId}"),
            [
                new TemplateParam("GroupId", request.GroupId),
                new TemplateParam("GroupVersionId", request.GroupVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupVersionResponse>(),
            GetGroupVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Logger Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLoggerDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLoggerDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a logger definition version.
    /// </remarks>
    public Task<GetLoggerDefinitionVersionResponse> GetLoggerDefinitionVersion(GetLoggerDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions/{LoggerDefinitionVersionId}"),
            [
                new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId),
                new TemplateParam("LoggerDefinitionVersionId", request.LoggerDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLoggerDefinitionVersionResponse>(),
            GetLoggerDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Logger Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLoggerDefinitionVersionResponse"/> of <see cref="GetLoggerDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a logger definition version.
    /// </remarks>
    public Task<ApiResult<GetLoggerDefinitionVersionResponse, GetLoggerDefinitionVersionError>> GetLoggerDefinitionVersionAsResult(GetLoggerDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions/{LoggerDefinitionVersionId}"),
            [
                new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId),
                new TemplateParam("LoggerDefinitionVersionId", request.LoggerDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLoggerDefinitionVersionResponse>(),
            GetLoggerDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a resource definition version, including which resources are included in the version.
    /// </remarks>
    public Task<GetResourceDefinitionVersionResponse> GetResourceDefinitionVersion(GetResourceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/greengrass/definition/resources/{ResourceDefinitionId}/versions/{ResourceDefinitionVersionId}"),
            [
                new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId),
                new TemplateParam("ResourceDefinitionVersionId", request.ResourceDefinitionVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceDefinitionVersionResponse>(),
            GetResourceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetResourceDefinitionVersionResponse"/> of <see cref="GetResourceDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a resource definition version, including which resources are included in the version.
    /// </remarks>
    public Task<ApiResult<GetResourceDefinitionVersionResponse, GetResourceDefinitionVersionError>> GetResourceDefinitionVersionAsResult(GetResourceDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/greengrass/definition/resources/{ResourceDefinitionId}/versions/{ResourceDefinitionVersionId}"),
            [
                new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId),
                new TemplateParam("ResourceDefinitionVersionId", request.ResourceDefinitionVersionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResourceDefinitionVersionResponse>(),
            GetResourceDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSubscriptionDefinitionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionDefinitionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a subscription definition version.
    /// </remarks>
    public Task<GetSubscriptionDefinitionVersionResponse> GetSubscriptionDefinitionVersion(GetSubscriptionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions/{SubscriptionDefinitionVersionId}"),
            [
                new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId),
                new TemplateParam("SubscriptionDefinitionVersionId", request.SubscriptionDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionDefinitionVersionResponse>(),
            GetSubscriptionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription Definition Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSubscriptionDefinitionVersionResponse"/> of <see cref="GetSubscriptionDefinitionVersionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a subscription definition version.
    /// </remarks>
    public Task<ApiResult<GetSubscriptionDefinitionVersionResponse, GetSubscriptionDefinitionVersionError>> GetSubscriptionDefinitionVersionAsResult(GetSubscriptionDefinitionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions/{SubscriptionDefinitionVersionId}"),
            [
                new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId),
                new TemplateParam("SubscriptionDefinitionVersionId", request.SubscriptionDefinitionVersionId),
            ],
            [new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionDefinitionVersionResponse>(),
            GetSubscriptionDefinitionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Component Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListComponentVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListComponentVersions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of all versions for a component. Greater versions are listed first.
    /// </remarks>
    public Task<ListComponentVersionsResponse> ListComponentVersions2(ListComponentVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/v2/components/{arn}/versions"),
            [new TemplateParam("arn", request.Arn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComponentVersionsResponse>(),
            ListComponentVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Component Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListComponentVersionsResponse"/> of <see cref="ListComponentVersions2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a paginated list of all versions for a component. Greater versions are listed first.
    /// </remarks>
    public Task<ApiResult<ListComponentVersionsResponse, ListComponentVersions2Error>> ListComponentVersions2AsResult(ListComponentVersions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/v2/components/{arn}/versions"),
            [new TemplateParam("arn", request.Arn)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListComponentVersionsResponse>(),
            ListComponentVersions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connector Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConnectorDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectorDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a connector definition, which are containers for connectors. Connectors run on the Greengrass core and contain built-in integration with local infrastructure, device protocols, AWS, and other cloud services.
    /// </remarks>
    public Task<ListConnectorDefinitionVersionsResponse> ListConnectorDefinitionVersions(ListConnectorDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/connectors/{ConnectorDefinitionId}/versions"),
            [new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorDefinitionVersionsResponse>(),
            ListConnectorDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Connector Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListConnectorDefinitionVersionsResponse"/> of <see cref="ListConnectorDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a connector definition, which are containers for connectors. Connectors run on the Greengrass core and contain built-in integration with local infrastructure, device protocols, AWS, and other cloud services.
    /// </remarks>
    public Task<ApiResult<ListConnectorDefinitionVersionsResponse, ListConnectorDefinitionVersionsError>> ListConnectorDefinitionVersionsAsResult(ListConnectorDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/connectors/{ConnectorDefinitionId}/versions"),
            [new TemplateParam("ConnectorDefinitionId", request.ConnectorDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConnectorDefinitionVersionsResponse>(),
            ListConnectorDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoreDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoreDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a core definition.
    /// </remarks>
    public Task<ListCoreDefinitionVersionsResponse> ListCoreDefinitionVersions(ListCoreDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions"),
            [new TemplateParam("CoreDefinitionId", request.CoreDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreDefinitionVersionsResponse>(),
            ListCoreDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Core Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoreDefinitionVersionsResponse"/> of <see cref="ListCoreDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a core definition.
    /// </remarks>
    public Task<ApiResult<ListCoreDefinitionVersionsResponse, ListCoreDefinitionVersionsError>> ListCoreDefinitionVersionsAsResult(ListCoreDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/cores/{CoreDefinitionId}/versions"),
            [new TemplateParam("CoreDefinitionId", request.CoreDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCoreDefinitionVersionsResponse>(),
            ListCoreDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Device Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDeviceDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDeviceDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a device definition.
    /// </remarks>
    public Task<ListDeviceDefinitionVersionsResponse> ListDeviceDefinitionVersions(ListDeviceDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions"),
            [new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDeviceDefinitionVersionsResponse>(),
            ListDeviceDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Device Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDeviceDefinitionVersionsResponse"/> of <see cref="ListDeviceDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a device definition.
    /// </remarks>
    public Task<ApiResult<ListDeviceDefinitionVersionsResponse, ListDeviceDefinitionVersionsError>> ListDeviceDefinitionVersionsAsResult(ListDeviceDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/devices/{DeviceDefinitionId}/versions"),
            [new TemplateParam("DeviceDefinitionId", request.DeviceDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDeviceDefinitionVersionsResponse>(),
            ListDeviceDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Function Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFunctionDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFunctionDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a Lambda function definition.
    /// </remarks>
    public Task<ListFunctionDefinitionVersionsResponse> ListFunctionDefinitionVersions(ListFunctionDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/functions/{FunctionDefinitionId}/versions"),
            [new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFunctionDefinitionVersionsResponse>(),
            ListFunctionDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Function Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFunctionDefinitionVersionsResponse"/> of <see cref="ListFunctionDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a Lambda function definition.
    /// </remarks>
    public Task<ApiResult<ListFunctionDefinitionVersionsResponse, ListFunctionDefinitionVersionsError>> ListFunctionDefinitionVersionsAsResult(ListFunctionDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/functions/{FunctionDefinitionId}/versions"),
            [new TemplateParam("FunctionDefinitionId", request.FunctionDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFunctionDefinitionVersionsResponse>(),
            ListFunctionDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Group Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGroupVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGroupVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a group.
    /// </remarks>
    public Task<ListGroupVersionsResponse> ListGroupVersions(ListGroupVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/versions"),
            [new TemplateParam("GroupId", request.GroupId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroupVersionsResponse>(),
            ListGroupVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Group Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListGroupVersionsResponse"/> of <see cref="ListGroupVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a group.
    /// </remarks>
    public Task<ApiResult<ListGroupVersionsResponse, ListGroupVersionsError>> ListGroupVersionsAsResult(ListGroupVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/versions"),
            [new TemplateParam("GroupId", request.GroupId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroupVersionsResponse>(),
            ListGroupVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Logger Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLoggerDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLoggerDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a logger definition.
    /// </remarks>
    public Task<ListLoggerDefinitionVersionsResponse> ListLoggerDefinitionVersions(ListLoggerDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions"),
            [new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLoggerDefinitionVersionsResponse>(),
            ListLoggerDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Logger Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListLoggerDefinitionVersionsResponse"/> of <see cref="ListLoggerDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a logger definition.
    /// </remarks>
    public Task<ApiResult<ListLoggerDefinitionVersionsResponse, ListLoggerDefinitionVersionsError>> ListLoggerDefinitionVersionsAsResult(ListLoggerDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/loggers/{LoggerDefinitionId}/versions"),
            [new TemplateParam("LoggerDefinitionId", request.LoggerDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLoggerDefinitionVersionsResponse>(),
            ListLoggerDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Resource Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListResourceDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListResourceDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a resource definition.
    /// </remarks>
    public Task<ListResourceDefinitionVersionsResponse> ListResourceDefinitionVersions(ListResourceDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/resources/{ResourceDefinitionId}/versions"),
            [new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListResourceDefinitionVersionsResponse>(),
            ListResourceDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Resource Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListResourceDefinitionVersionsResponse"/> of <see cref="ListResourceDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a resource definition.
    /// </remarks>
    public Task<ApiResult<ListResourceDefinitionVersionsResponse, ListResourceDefinitionVersionsError>> ListResourceDefinitionVersionsAsResult(ListResourceDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/resources/{ResourceDefinitionId}/versions"),
            [new TemplateParam("ResourceDefinitionId", request.ResourceDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListResourceDefinitionVersionsResponse>(),
            ListResourceDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscription Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSubscriptionDefinitionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSubscriptionDefinitionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a subscription definition.
    /// </remarks>
    public Task<ListSubscriptionDefinitionVersionsResponse> ListSubscriptionDefinitionVersions(ListSubscriptionDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions"),
            [new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionDefinitionVersionsResponse>(),
            ListSubscriptionDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Subscription Definition Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSubscriptionDefinitionVersionsResponse"/> of <see cref="ListSubscriptionDefinitionVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a subscription definition.
    /// </remarks>
    public Task<ApiResult<ListSubscriptionDefinitionVersionsResponse, ListSubscriptionDefinitionVersionsError>> ListSubscriptionDefinitionVersionsAsResult(ListSubscriptionDefinitionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/definition/subscriptions/{SubscriptionDefinitionId}/versions"),
            [new TemplateParam("SubscriptionDefinitionId", request.SubscriptionDefinitionId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSubscriptionDefinitionVersionsResponse>(),
            ListSubscriptionDefinitionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
