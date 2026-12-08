using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIotGreengrass.Core.ErrorResponse;
using AmazonIotGreengrass.Core.Models;
using AmazonIotGreengrass.Models;

namespace AmazonIotGreengrass.Errors;

public sealed class DisassociateServiceRoleFromAccountError : ApiError
{
    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private DisassociateServiceRoleFromAccountError(Optional<InternalServerException> internalServerExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerExceptionValue = internalServerExceptionValue;
    }

    private static DisassociateServiceRoleFromAccountError AsInternalServerException(InternalServerException value) =>
        new(Optional<InternalServerException>.Some(value), default);

    private static DisassociateServiceRoleFromAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerException, TResult> onInternalServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DisassociateServiceRoleFromAccountError)} holds no value.")
        };

    public void Match(Action<InternalServerException> onInternalServerException, Action<RawError> otherwise)
    {
        if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DisassociateServiceRoleFromAccountError)} holds no value.");
    }

    private static Task<DisassociateServiceRoleFromAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DisassociateServiceRoleFromAccountError> Response { get; } = new(Create);
}
