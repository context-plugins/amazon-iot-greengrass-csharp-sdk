using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core.ErrorResponse;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Errors;

public sealed class CreateLoggerDefinitionVersionError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private CreateLoggerDefinitionVersionError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
    }

    private static CreateLoggerDefinitionVersionError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default);

    private static CreateLoggerDefinitionVersionError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(CreateLoggerDefinitionVersionError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException, Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateLoggerDefinitionVersionError)} holds no value.");
    }

    private static Task<CreateLoggerDefinitionVersionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateLoggerDefinitionVersionError> Response { get; } = new(Create);
}
