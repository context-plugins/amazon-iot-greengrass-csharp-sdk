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
using AmazonIotGreengrass.Requests.Certificateauthorities;

namespace AmazonIotGreengrass.Api;

public sealed class Certificateauthorities
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Certificateauthorities(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Group Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGroupCertificateAuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGroupCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a CA for the group. If a CA already exists, it will rotate the existing CA.
    /// </remarks>
    public Task<CreateGroupCertificateAuthorityResponse> CreateGroupCertificateAuthority(CreateGroupCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CreateGroupCertificateAuthorityResponse>(),
            CreateGroupCertificateAuthorityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Group Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateGroupCertificateAuthorityResponse"/> of <see cref="CreateGroupCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Creates a CA for the group. If a CA already exists, it will rotate the existing CA.
    /// </remarks>
    public Task<ApiResult<CreateGroupCertificateAuthorityResponse, CreateGroupCertificateAuthorityError>> CreateGroupCertificateAuthorityAsResult(CreateGroupCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [
                new HeaderParam("X-Amzn-Client-Token", request.XAmznClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CreateGroupCertificateAuthorityResponse>(),
            CreateGroupCertificateAuthorityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGroupCertificateAuthorityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGroupCertificateAuthorityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retreives the CA associated with a group. Returns the public key of the CA.
    /// </remarks>
    public Task<GetGroupCertificateAuthorityResponse> GetGroupCertificateAuthority(GetGroupCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/{CertificateAuthorityId}"),
            [
                new TemplateParam("CertificateAuthorityId", request.CertificateAuthorityId),
                new TemplateParam("GroupId", request.GroupId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupCertificateAuthorityResponse>(),
            GetGroupCertificateAuthorityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Certificate Authority
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetGroupCertificateAuthorityResponse"/> of <see cref="GetGroupCertificateAuthorityError"/> instance.</returns>
    /// <remarks>
    /// Retreives the CA associated with a group. Returns the public key of the CA.
    /// </remarks>
    public Task<ApiResult<GetGroupCertificateAuthorityResponse, GetGroupCertificateAuthorityError>> GetGroupCertificateAuthorityAsResult(GetGroupCertificateAuthorityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/{CertificateAuthorityId}"),
            [
                new TemplateParam("CertificateAuthorityId", request.CertificateAuthorityId),
                new TemplateParam("GroupId", request.GroupId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupCertificateAuthorityResponse>(),
            GetGroupCertificateAuthorityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Certificate Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGroupCertificateConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGroupCertificateConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current configuration for the CA used by the group.
    /// </remarks>
    public Task<GetGroupCertificateConfigurationResponse> GetGroupCertificateConfiguration(GetGroupCertificateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/configuration/expiry"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupCertificateConfigurationResponse>(),
            GetGroupCertificateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Group Certificate Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetGroupCertificateConfigurationResponse"/> of <see cref="GetGroupCertificateConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the current configuration for the CA used by the group.
    /// </remarks>
    public Task<ApiResult<GetGroupCertificateConfigurationResponse, GetGroupCertificateConfigurationError>> GetGroupCertificateConfigurationAsResult(GetGroupCertificateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/configuration/expiry"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGroupCertificateConfigurationResponse>(),
            GetGroupCertificateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Group Certificate Authorities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGroupCertificateAuthoritiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGroupCertificateAuthoritiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current CAs for a group.
    /// </remarks>
    public Task<ListGroupCertificateAuthoritiesResponse> ListGroupCertificateAuthorities(ListGroupCertificateAuthoritiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroupCertificateAuthoritiesResponse>(),
            ListGroupCertificateAuthoritiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Group Certificate Authorities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListGroupCertificateAuthoritiesResponse"/> of <see cref="ListGroupCertificateAuthoritiesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the current CAs for a group.
    /// </remarks>
    public Task<ApiResult<ListGroupCertificateAuthoritiesResponse, ListGroupCertificateAuthoritiesError>> ListGroupCertificateAuthoritiesAsResult(ListGroupCertificateAuthoritiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGroupCertificateAuthoritiesResponse>(),
            ListGroupCertificateAuthoritiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Group Certificate Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGroupCertificateConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGroupCertificateConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the Certificate expiry time for a group.
    /// </remarks>
    public Task<UpdateGroupCertificateConfigurationResponse> UpdateGroupCertificateConfiguration(UpdateGroupCertificateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/configuration/expiry"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGroupCertificateConfigurationResponse>(),
            UpdateGroupCertificateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Group Certificate Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateGroupCertificateConfigurationResponse"/> of <see cref="UpdateGroupCertificateConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the Certificate expiry time for a group.
    /// </remarks>
    public Task<ApiResult<UpdateGroupCertificateConfigurationResponse, UpdateGroupCertificateConfigurationError>> UpdateGroupCertificateConfigurationAsResult(UpdateGroupCertificateConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/greengrass/groups/{GroupId}/certificateauthorities/configuration/expiry"),
            [new TemplateParam("GroupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGroupCertificateConfigurationResponse>(),
            UpdateGroupCertificateConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
