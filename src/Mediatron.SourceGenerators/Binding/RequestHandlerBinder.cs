using System.Collections.Immutable;

using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Binding;

/// <summary>
/// Matches requests with their corresponding handlers
/// and validates handler uniqueness.
/// </summary>
internal static class RequestHandlerBinder
{
    public static RequestHandlerBinderResult Bind(
        RequestDescriptor request,
        RequestHandlerLookup handlerLookup,
        Location location)
    {
        ImmutableArray<RequestHandlerDescriptor> matchingHandlers =
            handlerLookup.GetHandlers(request.ServiceIdentity);

        if (matchingHandlers.Length == 0)
        {
            return CreateMissingHandlerFailure(
                request,
                location);
        }

        if (matchingHandlers.Length > 1)
        {
            return CreateMultipleHandlersFailure(
                request,
                matchingHandlers,
                location);
        }

        RequestHandlerBinderPair pair = new(
            request,
            matchingHandlers[0]);

        return RequestHandlerBinderResult.Success(pair);
    }

    private static RequestHandlerBinderResult CreateMissingHandlerFailure(
        RequestDescriptor request,
        Location location)
    {
        Diagnostic diagnostic = Diagnostic.Create(
            DiagnosticDescriptors.MissingRequestHandler,
            location,
            request.RequestType);

        return RequestHandlerBinderResult.Failure(diagnostic);
    }

    private static RequestHandlerBinderResult CreateMultipleHandlersFailure(
        RequestDescriptor request,
        IEnumerable<RequestHandlerDescriptor> handlers,
        Location location)
    {
        string handlerNames = string.Join(
            ", ",
            handlers.Select(handler => handler.ImplementationType));

        Diagnostic diagnostic = Diagnostic.Create(
            DiagnosticDescriptors.MultipleRequestHandlers,
            location,
            request.RequestType,
            handlerNames);

        return RequestHandlerBinderResult.Failure(diagnostic);
    }
}