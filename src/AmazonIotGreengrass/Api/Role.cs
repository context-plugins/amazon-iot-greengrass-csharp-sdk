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
using AmazonIotGreengrass.Requests.Role;

namespace AmazonIotGreengrass.Api;

public sealed class Role
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Role(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Role To Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateRoleToGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateRoleToGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a role with a group. Your Greengrass core will use the role to access AWS cloud services. The role's permissions should allow Greengrass core Lambda functions to perform actions against the cloud.
    /// </remarks>
    public Task<AssociateRoleToGroupResponse> AssociateRoleToGroup(AssociateRoleToGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateRoleToGroupResponse>(),
            AssociateRoleToGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Role To Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateRoleToGroupResponse"/> of <see cref="AssociateRoleToGroupError"/> instance.</returns>
    /// <remarks>
    /// Associates a role with a group. Your Greengrass core will use the role to access AWS cloud services. The role's permissions should allow Greengrass core Lambda functions to perform actions against the cloud.
    /// </remarks>
    public Task<ApiResult<AssociateRoleToGroupResponse, AssociateRoleToGroupError>> AssociateRoleToGroupAsResult(AssociateRoleToGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateRoleToGroupResponse>(),
            AssociateRoleToGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Role From Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateRoleFromGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateRoleFromGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates the role from a group.
    /// </remarks>
    public Task<DisassociateRoleFromGroupResponse> DisassociateRoleFromGroup(DisassociateRoleFromGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateRoleFromGroupResponse>(),
            DisassociateRoleFromGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Role From Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateRoleFromGroupResponse"/> of <see cref="DisassociateRoleFromGroupError"/> instance.</returns>
    /// <remarks>
    /// Disassociates the role from a group.
    /// </remarks>
    public Task<ApiResult<DisassociateRoleFromGroupResponse, DisassociateRoleFromGroupError>> DisassociateRoleFromGroupAsResult(DisassociateRoleFromGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DisassociateRoleFromGroupResponse>(),
            DisassociateRoleFromGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Associated Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssociatedRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssociatedRoleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the role associated with a particular group.
    /// </remarks>
    public Task<GetAssociatedRoleResponse> GetAssociatedRole(GetAssociatedRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssociatedRoleResponse>(),
            GetAssociatedRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Associated Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssociatedRoleResponse"/> of <see cref="GetAssociatedRoleError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the role associated with a particular group.
    /// </remarks>
    public Task<ApiResult<GetAssociatedRoleResponse, GetAssociatedRoleError>> GetAssociatedRoleAsResult(GetAssociatedRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/role"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssociatedRoleResponse>(),
            GetAssociatedRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
