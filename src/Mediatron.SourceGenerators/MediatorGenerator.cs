using System.Collections.Immutable;
using System.Text;

using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Emitters;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators;

/// <summary>
/// Generates strongly typed mediator implementations and dependency injection registrations.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class MediatorGenerator : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults =
            CreateRequestDiscoveryProvider(context);

        RegisterDiscoveryDiagnostics(context, discoveryResults);

        IncrementalValuesProvider<RequestDiscoveryResult> requests =
            CreateRequestProvider(discoveryResults);

        IncrementalValueProvider<HandlerLookup> handlers =
            CreateHandlerProvider(context);

        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults =
            CreateBindProvider(requests, handlers);

        RegisterBindingDiagnostics(context, bindResults);

        IncrementalValuesProvider<RequestHandlerBinderPair> pairs =
            CreatePairProvider(bindResults);

        IncrementalValuesProvider<RequestDescriptor> validatedRequests = pairs
            .Select(static (pair, _) => pair.Request)
            .WithTrackingName("ValidatedRequests");

        RegisterRequestSources(context, validatedRequests);

        RegisterCommonSources(context, pairs);
    }

    private static IncrementalValuesProvider<RequestDiscoveryResult> CreateRequestDiscoveryProvider(
        IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: RequestDiscovery.IsCandidate,
                transform: RequestDiscovery.DiscoverWithDiagnostics)
            .Where(static result => result is not null)
            .Select(static (result, _) => result!)
            .WithTrackingName("RequestDiscovery");
    }

    private static IncrementalValuesProvider<RequestDiscoveryResult> CreateRequestProvider(
        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults)
    {
        return discoveryResults
            .Where(static result => result.Request is not null);
    }

    private static IncrementalValueProvider<HandlerLookup> CreateHandlerProvider(
        IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: HandlerDiscovery.IsCandidate,
                transform: HandlerDiscovery.Discover)
            .Where(static handlers => !handlers.IsDefaultOrEmpty)
            .SelectMany(static (handlers, _) => handlers)
            .Collect()
            .Select(static (handlers, _) => new HandlerLookup(handlers))
            .WithTrackingName("HandlerLookup");
    }

    private static IncrementalValuesProvider<RequestHandlerBinderResult> CreateBindProvider(
        IncrementalValuesProvider<RequestDiscoveryResult> requests,
        IncrementalValueProvider<HandlerLookup> handlers)
    {
        return requests
            .Combine(handlers)
            .Select(static (input, _) =>
                RequestHandlerBinder.Bind(
                    input.Left.Request!,
                    input.Right,
                    input.Left.Location))
            .WithTrackingName("RequestHandlerBinding");
    }

    private static IncrementalValuesProvider<RequestHandlerBinderPair> CreatePairProvider(
        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults)
    {
        return bindResults
            .Where(static result => result.Pair is not null)
            .Select(static (result, _) => result.Pair!)
            .WithTrackingName("RequestHandlerPairs");
    }

    private static void RegisterDiscoveryDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults)
    {
        IncrementalValuesProvider<Diagnostic> diagnostics = discoveryResults
            .Where(static result => result.Diagnostic is not null)
            .Select(static (result, _) => result.Diagnostic!);

        context.RegisterSourceOutput(
            diagnostics,
            static (context, diagnostic) => context.ReportDiagnostic(diagnostic));
    }

    private static void RegisterBindingDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults)
    {
        IncrementalValuesProvider<Diagnostic> diagnostics = bindResults
            .Where(static result => result.Diagnostic is not null)
            .Select(static (result, _) => result.Diagnostic!);

        context.RegisterSourceOutput(
            diagnostics,
            static (context, diagnostic) => context.ReportDiagnostic(diagnostic));
    }

    private static void RegisterRequestSources(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestDescriptor> requests)
    {
        context.RegisterSourceOutput(
            requests,
            static (context, request) =>
            {
                string hintName = HintNameGenerator.CreateRequestHintName(request.RequestType);

                string source = RequestEmitter.Emit(request);

                context.AddSource(hintName, SourceText.From(source, Encoding.UTF8));
            });
    }

    private static void RegisterCommonSources(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestHandlerBinderPair> pairs)
    {
        IncrementalValueProvider<ImmutableArray<RequestHandlerBinderPair>> collectedPairs = pairs.Collect();

        IncrementalValueProvider<bool> hasRequests =
            collectedPairs.Select(static (items, _) => !items.IsDefaultOrEmpty);

        context.RegisterSourceOutput(
            hasRequests,
            static (context, hasRequests) =>
            {
                if (!hasRequests)
                {
                    return;
                }

                string source = MediatorEmitter.Emit();

                context.AddSource("Mediator.g.cs", SourceText.From(source, Encoding.UTF8));
            });

        context.RegisterSourceOutput(
            collectedPairs,
            static (context, pairs) =>
            {
                if (pairs.IsDefaultOrEmpty)
                {
                    return;
                }

                string source = DependencyInjectionEmitter.Emit(pairs);

                context.AddSource(
                    "ServiceCollectionExtensions.g.cs",
                    SourceText.From(source, Encoding.UTF8));
            });
    }
}