using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core;
using AmazonIotGreengrass.Core.Exceptions;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Core.Request;
using AmazonIotGreengrass.Core.Response;
using AmazonIotGreengrass.Errors;
using AmazonIotGreengrass.Models;
using AmazonIotGreengrass.Requests.Operations;

namespace AmazonIotGreengrass.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Bulk Deployment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBulkDeploymentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBulkDeploymentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status of a bulk deployment.
    /// </remarks>
    public Task<GetBulkDeploymentStatusResponse> GetBulkDeploymentStatus(GetBulkDeploymentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/status"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBulkDeploymentStatusResponse>(),
            GetBulkDeploymentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Bulk Deployment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetBulkDeploymentStatusResponse"/> of <see cref="GetBulkDeploymentStatusError"/> instance.</returns>
    /// <remarks>
    /// Returns the status of a bulk deployment.
    /// </remarks>
    public Task<ApiResult<GetBulkDeploymentStatusResponse, GetBulkDeploymentStatusError>> GetBulkDeploymentStatusAsResult(GetBulkDeploymentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/status"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBulkDeploymentStatusResponse>(),
            GetBulkDeploymentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deployment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDeploymentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDeploymentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status of a deployment.
    /// </remarks>
    public Task<GetDeploymentStatusResponse> GetDeploymentStatus(GetDeploymentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/deployments/{DeploymentId}/status"),
            [new TemplateParam("DeploymentId", request.DeploymentId), new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeploymentStatusResponse>(),
            GetDeploymentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deployment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDeploymentStatusResponse"/> of <see cref="GetDeploymentStatusError"/> instance.</returns>
    /// <remarks>
    /// Returns the status of a deployment.
    /// </remarks>
    public Task<ApiResult<GetDeploymentStatusResponse, GetDeploymentStatusError>> GetDeploymentStatusAsResult(GetDeploymentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/deployments/{DeploymentId}/status"),
            [new TemplateParam("DeploymentId", request.DeploymentId), new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeploymentStatusResponse>(),
            GetDeploymentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Runtime Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetThingRuntimeConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetThingRuntimeConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the runtime configuration of a thing.
    /// </remarks>
    public Task<GetThingRuntimeConfigurationResponse> GetThingRuntimeConfiguration(GetThingRuntimeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/things/{ThingName}/runtimeconfig"),
            [new TemplateParam("ThingName", request.ThingName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThingRuntimeConfigurationResponse>(),
            GetThingRuntimeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Thing Runtime Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetThingRuntimeConfigurationResponse"/> of <see cref="GetThingRuntimeConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Get the runtime configuration of a thing.
    /// </remarks>
    public Task<ApiResult<GetThingRuntimeConfigurationResponse, GetThingRuntimeConfigurationError>> GetThingRuntimeConfigurationAsResult(GetThingRuntimeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/things/{ThingName}/runtimeconfig"),
            [new TemplateParam("ThingName", request.ThingName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetThingRuntimeConfigurationResponse>(),
            GetThingRuntimeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Bulk Deployment Detailed Reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBulkDeploymentDetailedReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBulkDeploymentDetailedReportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a paginated list of the deployments that have been started in a bulk deployment operation, and their current deployment status.
    /// </remarks>
    public Task<ListBulkDeploymentDetailedReportsResponse> ListBulkDeploymentDetailedReports(ListBulkDeploymentDetailedReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/detailed-reports"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBulkDeploymentDetailedReportsResponse>(),
            ListBulkDeploymentDetailedReportsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Bulk Deployment Detailed Reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBulkDeploymentDetailedReportsResponse"/> of <see cref="ListBulkDeploymentDetailedReportsError"/> instance.</returns>
    /// <remarks>
    /// Gets a paginated list of the deployments that have been started in a bulk deployment operation, and their current deployment status.
    /// </remarks>
    public Task<ApiResult<ListBulkDeploymentDetailedReportsResponse, ListBulkDeploymentDetailedReportsError>> ListBulkDeploymentDetailedReportsAsResult(ListBulkDeploymentDetailedReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/detailed-reports"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBulkDeploymentDetailedReportsResponse>(),
            ListBulkDeploymentDetailedReportsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResetDeploymentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResetDeploymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resets a group's deployments.
    /// </remarks>
    public Task<ResetDeploymentsResponse> ResetDeployments(ResetDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/deployments/$reset"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResetDeploymentsResponse>(),
            ResetDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResetDeploymentsResponse"/> of <see cref="ResetDeploymentsError"/> instance.</returns>
    /// <remarks>
    /// Resets a group's deployments.
    /// </remarks>
    public Task<ApiResult<ResetDeploymentsResponse, ResetDeploymentsError>> ResetDeploymentsAsResult(ResetDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/deployments/$reset"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResetDeploymentsResponse>(),
            ResetDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Bulk Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopBulkDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops the execution of a bulk deployment. This action returns a status of ''Stopping'' until the deployment is stopped. You cannot start a new bulk deployment while a previous deployment is in the ''Stopping'' state. This action doesn't rollback completed deployments or cancel pending deployments.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopBulkDeployment(StopBulkDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/$stop"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopBulkDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Bulk Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StopBulkDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Stops the execution of a bulk deployment. This action returns a status of ''Stopping'' until the deployment is stopped. You cannot start a new bulk deployment while a previous deployment is in the ''Stopping'' state. This action doesn't rollback completed deployments or cancel pending deployments.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopBulkDeploymentError>> StopBulkDeploymentAsResult(StopBulkDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/bulk/deployments/{BulkDeploymentId}/$stop"),
            [new TemplateParam("BulkDeploymentId", request.BulkDeploymentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopBulkDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Runtime Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateThingRuntimeConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the runtime configuration of a thing.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateThingRuntimeConfiguration(UpdateThingRuntimeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/things/{ThingName}/runtimeconfig"),
            [new TemplateParam("ThingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingRuntimeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Thing Runtime Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateThingRuntimeConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the runtime configuration of a thing.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateThingRuntimeConfigurationError>> UpdateThingRuntimeConfigurationAsResult(UpdateThingRuntimeConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/things/{ThingName}/runtimeconfig"),
            [new TemplateParam("ThingName", request.ThingName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateThingRuntimeConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
