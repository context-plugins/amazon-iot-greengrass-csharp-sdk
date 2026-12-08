using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core.ErrorResponse;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Errors;

public sealed class CreateFunctionDefinitionError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private CreateFunctionDefinitionError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
    }

    private static CreateFunctionDefinitionError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default);

    private static CreateFunctionDefinitionError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(CreateFunctionDefinitionError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException, Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateFunctionDefinitionError)} holds no value.");
    }

    private static Task<CreateFunctionDefinitionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateFunctionDefinitionError> Response { get; } = new(Create);
}
