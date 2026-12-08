using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core.ErrorResponse;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Errors;

public sealed class ListDeviceDefinitionVersionsError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private ListDeviceDefinitionVersionsError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
    }

    private static ListDeviceDefinitionVersionsError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default);

    private static ListDeviceDefinitionVersionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListDeviceDefinitionVersionsError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException, Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListDeviceDefinitionVersionsError)} holds no value.");
    }

    private static Task<ListDeviceDefinitionVersionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListDeviceDefinitionVersionsError> Response { get; } = new(Create);
}
