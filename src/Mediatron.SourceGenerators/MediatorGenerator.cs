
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
/// Generates strongly typed mediator implementations
/// and dependency injection registrations.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class MediatorGenerator : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<RequestHandlerBinderPair> requestPairs =
            InitializeRequestPipeline(context);

        IncrementalValuesProvider<NotificationHandlerBinderGroup> notificationGroups =
            InitializeNotificationPipeline(context);

        RegisterCommonSources(context, requestPairs, notificationGroups);
    }

    private static IncrementalValuesProvider<RequestHandlerBinderPair> InitializeRequestPipeline(
        IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults =
            CreateRequestDiscoveryProvider(context);

        RegisterRequestDiscoveryDiagnostics(context, discoveryResults);

        IncrementalValuesProvider<RequestDiscoveryResult> requests =
            CreateRequestProvider(discoveryResults);

        IncrementalValueProvider<RequestHandlerLookup> handlers =
            CreateHandlerProvider(context);

        IncrementalValuesProvider<RequestHandlerBinderResult> bindingResults =
            CreateRequestBindingProvider(requests, handlers);

        RegisterRequestBindingDiagnostics(context, bindingResults);

        IncrementalValuesProvider<RequestHandlerBinderPair> pairs =
            CreatePairProvider(bindingResults);

        IncrementalValuesProvider<RequestDescriptor> validatedRequests = pairs
            .Select(static (pair, _) => pair.Request)
            .WithTrackingName("ValidatedRequests");

        RegisterRequestSources(context, validatedRequests);

        return pairs;
    }

    private static IncrementalValuesProvider<NotificationHandlerBinderGroup> InitializeNotificationPipeline(
        IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<NotificationDiscoveryResult> discoveryResults =
            CreateNotificationDiscoveryProvider(context);

        RegisterNotificationDiscoveryDiagnostics(context, discoveryResults);

        IncrementalValuesProvider<NotificationDescriptor> notifications =
            CreateNotificationProvider(discoveryResults);

        IncrementalValueProvider<NotificationHandlerLookup> handlers =
            CreateNotificationHandlerProvider(context);

        IncrementalValuesProvider<NotificationHandlerBinderGroup> groups =
            CreateNotificationBindingProvider(notifications, handlers);

        RegisterNotificationSources(context, notifications);

        return groups;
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

    private static IncrementalValueProvider<RequestHandlerLookup> CreateHandlerProvider(
        IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: RequestHandlerDiscovery.IsCandidate,
                transform: RequestHandlerDiscovery.Discover)
            .Where(static handlers => !handlers.IsDefaultOrEmpty)
            .SelectMany(static (handlers, _) => handlers)
            .Collect()
            .Select(static (handlers, _) => new RequestHandlerLookup(handlers))
            .WithTrackingName("HandlerLookup");
    }

    private static IncrementalValuesProvider<RequestHandlerBinderResult> CreateRequestBindingProvider(
        IncrementalValuesProvider<RequestDiscoveryResult> requests,
        IncrementalValueProvider<RequestHandlerLookup> handlers)
    {
        return requests
            .Combine(handlers)
            .Select(static (input, _) =>
                RequestHandlerBinder.Bind(
                    input.Left.Request!,
                    input.Right,
                    input.Left.Location))
            .WithTrackingName("RequestHandlerMatching");
    }

    private static IncrementalValuesProvider<RequestHandlerBinderPair> CreatePairProvider(
        IncrementalValuesProvider<RequestHandlerBinderResult> bindingResults)
    {
        return bindingResults
            .Where(static result => result.Pair is not null)
            .Select(static (result, _) => result.Pair!)
            .WithTrackingName("RequestHandlerPairs");
    }

    private static IncrementalValuesProvider<NotificationDiscoveryResult> CreateNotificationDiscoveryProvider(
        IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: NotificationDiscovery.IsCandidate,
                transform: NotificationDiscovery.DiscoverWithDiagnostics)
            .Where(static result => result is not null)
            .Select(static (result, _) => result!)
            .WithTrackingName("NotificationDiscovery");
    }

    private static IncrementalValuesProvider<NotificationDescriptor> CreateNotificationProvider(
        IncrementalValuesProvider<NotificationDiscoveryResult> discoveryResults)
    {
        return discoveryResults
            .Where(static result => result.Notification is not null)
            .Select(static (result, _) => result.Notification!)
            .WithTrackingName("ValidatedNotifications");
    }

    private static IncrementalValueProvider<NotificationHandlerLookup> CreateNotificationHandlerProvider(
        IncrementalGeneratorInitializationContext context)
    {
        return context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: NotificationHandlerDiscovery.IsCandidate,
                transform: NotificationHandlerDiscovery.Discover)
            .Where(static handlers => !handlers.IsDefaultOrEmpty)
            .SelectMany(static (handlers, _) => handlers)
            .Collect()
            .Select(static (handlers, _) => new NotificationHandlerLookup(handlers))
            .WithTrackingName("NotificationHandlerLookup");
    }

    private static IncrementalValuesProvider<NotificationHandlerBinderGroup> CreateNotificationBindingProvider(
        IncrementalValuesProvider<NotificationDescriptor> notifications,
        IncrementalValueProvider<NotificationHandlerLookup> handlers)
    {
        return notifications
            .Combine(handlers)
            .Select(static (input, _) =>
                NotificationHandlerBinder.Bind(
                    input.Left,
                    input.Right))
            .WithTrackingName("NotificationHandlerBinding");
    }

    private static void RegisterRequestDiscoveryDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults)
    {
        IncrementalValuesProvider<Diagnostic> diagnostics = discoveryResults
            .Where(static result => result.Diagnostic is not null)
            .Select(static (result, _) => result.Diagnostic!);

        RegisterDiagnostics(context, diagnostics);
    }

    private static void RegisterRequestBindingDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestHandlerBinderResult> bindingResults)
    {
        IncrementalValuesProvider<Diagnostic> diagnostics = bindingResults
            .Where(static result => result.Diagnostic is not null)
            .Select(static (result, _) => result.Diagnostic!);

        RegisterDiagnostics(context, diagnostics);
    }

    private static void RegisterNotificationDiscoveryDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<NotificationDiscoveryResult> discoveryResults)
    {
        IncrementalValuesProvider<Diagnostic> diagnostics = discoveryResults
            .Where(static result => result.Diagnostic is not null)
            .Select(static (result, _) => result.Diagnostic!);

        RegisterDiagnostics(context, diagnostics);
    }

    private static void RegisterDiagnostics(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<Diagnostic> diagnostics)
    {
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
                string hintName = HintNameGenerator.CreateRequestHintName(
                    request.RequestType);

                string source = RequestEmitter.Emit(request);

                context.AddSource(
                    hintName,
                    SourceText.From(source, Encoding.UTF8));
            });
    }

    private static void RegisterNotificationSources(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<NotificationDescriptor> notifications)
    {
        context.RegisterSourceOutput(
            notifications,
            static (context, notification) =>
            {
                string hintName = HintNameGenerator.CreateNotificationHintName(
                    notification.NotificationType);

                string source = NotificationEmitter.Emit(notification);

                context.AddSource(
                    hintName,
                    SourceText.From(source, Encoding.UTF8));
            });
    }

    private static void RegisterCommonSources(
        IncrementalGeneratorInitializationContext context,
        IncrementalValuesProvider<RequestHandlerBinderPair> requestPairs,
        IncrementalValuesProvider<NotificationHandlerBinderGroup> notificationGroups)
    {
        IncrementalValueProvider<ImmutableArray<RequestHandlerBinderPair>> collectedRequests =
            requestPairs.Collect();

        IncrementalValueProvider<ImmutableArray<NotificationHandlerBinderGroup>> collectedNotifications =
            notificationGroups.Collect();

        RegisterMediatorSource(
            context,
            collectedRequests,
            collectedNotifications);

        RegisterDependencyInjectionSource(
            context,
            collectedRequests,
            collectedNotifications);
    }

    private static void RegisterMediatorSource(
        IncrementalGeneratorInitializationContext context,
        IncrementalValueProvider<ImmutableArray<RequestHandlerBinderPair>> requests,
        IncrementalValueProvider<ImmutableArray<NotificationHandlerBinderGroup>> notifications)
    {
        IncrementalValueProvider<bool> hasMessages = requests
            .Combine(notifications)
            .Select(static (input, _) =>
                !input.Left.IsDefaultOrEmpty ||
                !input.Right.IsDefaultOrEmpty)
            .WithTrackingName("HasMessages");

        context.RegisterSourceOutput(
            hasMessages,
            static (context, hasMessages) =>
            {
                if (!hasMessages)
                {
                    return;
                }

                string source = MediatorEmitter.Emit();

                context.AddSource(
                    "Mediator.g.cs",
                    SourceText.From(source, Encoding.UTF8));
            });
    }

    private static void RegisterDependencyInjectionSource(
        IncrementalGeneratorInitializationContext context,
        IncrementalValueProvider<ImmutableArray<RequestHandlerBinderPair>> requests,
        IncrementalValueProvider<ImmutableArray<NotificationHandlerBinderGroup>> notifications)
    {
        context.RegisterSourceOutput(
            requests.Combine(notifications),
            static (context, input) =>
            {
                if (input.Left.IsDefaultOrEmpty &&
                    input.Right.IsDefaultOrEmpty)
                {
                    return;
                }

                string source = DependencyInjectionEmitter.Emit(
                    input.Left,
                    input.Right);

                context.AddSource(
                    "ServiceCollectionExtensions.g.cs",
                    SourceText.From(source, Encoding.UTF8));
            });
    }
}






//using System.Collections.Immutable;
//using System.Text;

//using Mediatron.SourceGenerators.Binding;
//using Mediatron.SourceGenerators.Discovery;
//using Mediatron.SourceGenerators.Emitters;
//using Mediatron.SourceGenerators.Models;
//using Mediatron.SourceGenerators.Utilities;

//using Microsoft.CodeAnalysis;
//using Microsoft.CodeAnalysis.Text;

//namespace Mediatron.SourceGenerators;

///// <summary>
///// Generates strongly typed mediator implementations and dependency injection registrations.
///// </summary>
//[Generator(LanguageNames.CSharp)]
//public sealed class MediatorGenerator : IIncrementalGenerator
//{
//    /// <inheritdoc />
//    public void Initialize(IncrementalGeneratorInitializationContext context)
//    {
//        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults =
//            CreateRequestDiscoveryProvider(context);

//        RegisterDiscoveryDiagnostics(context, discoveryResults);

//        IncrementalValuesProvider<RequestDiscoveryResult> requests =
//            CreateRequestProvider(discoveryResults);

//        IncrementalValueProvider<RequestHandlerLookup> handlers =
//            CreateHandlerProvider(context);

//        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults =
//            CreateBindProvider(requests, handlers);

//        RegisterBindingDiagnostics(context, bindResults);

//        IncrementalValuesProvider<RequestHandlerBinderPair> pairs =
//            CreatePairProvider(bindResults);

//        IncrementalValuesProvider<RequestDescriptor> validatedRequests = pairs
//            .Select(static (pair, _) => pair.Request)
//            .WithTrackingName("ValidatedRequests");

//        RegisterRequestSources(context, validatedRequests);

//        RegisterCommonSources(context, pairs);
//    }

//    private static IncrementalValuesProvider<RequestDiscoveryResult> CreateRequestDiscoveryProvider(
//        IncrementalGeneratorInitializationContext context)
//    {
//        return context.SyntaxProvider
//            .CreateSyntaxProvider(
//                predicate: RequestDiscovery.IsCandidate,
//                transform: RequestDiscovery.DiscoverWithDiagnostics)
//            .Where(static result => result is not null)
//            .Select(static (result, _) => result!)
//            .WithTrackingName("RequestDiscovery");
//    }

//    private static IncrementalValuesProvider<RequestDiscoveryResult> CreateRequestProvider(
//        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults)
//    {
//        return discoveryResults
//            .Where(static result => result.Request is not null);
//    }

//    private static IncrementalValueProvider<RequestHandlerLookup> CreateHandlerProvider(
//        IncrementalGeneratorInitializationContext context)
//    {
//        return context.SyntaxProvider
//            .CreateSyntaxProvider(
//                predicate: RequestHandlerDiscovery.IsCandidate,
//                transform: RequestHandlerDiscovery.Discover)
//            .Where(static handlers => !handlers.IsDefaultOrEmpty)
//            .SelectMany(static (handlers, _) => handlers)
//            .Collect()
//            .Select(static (handlers, _) => new RequestHandlerLookup(handlers))
//            .WithTrackingName("HandlerLookup");
//    }

//    private static IncrementalValuesProvider<RequestHandlerBinderResult> CreateBindProvider(
//        IncrementalValuesProvider<RequestDiscoveryResult> requests,
//        IncrementalValueProvider<RequestHandlerLookup> handlers)
//    {
//        return requests
//            .Combine(handlers)
//            .Select(static (input, _) =>
//                RequestHandlerBinder.Bind(
//                    input.Left.Request!,
//                    input.Right,
//                    input.Left.Location))
//            .WithTrackingName("RequestHandlerBinding");
//    }

//    private static IncrementalValuesProvider<RequestHandlerBinderPair> CreatePairProvider(
//        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults)
//    {
//        return bindResults
//            .Where(static result => result.Pair is not null)
//            .Select(static (result, _) => result.Pair!)
//            .WithTrackingName("RequestHandlerPairs");
//    }

//    private static void RegisterDiscoveryDiagnostics(
//        IncrementalGeneratorInitializationContext context,
//        IncrementalValuesProvider<RequestDiscoveryResult> discoveryResults)
//    {
//        IncrementalValuesProvider<Diagnostic> diagnostics = discoveryResults
//            .Where(static result => result.Diagnostic is not null)
//            .Select(static (result, _) => result.Diagnostic!);

//        context.RegisterSourceOutput(
//            diagnostics,
//            static (context, diagnostic) => context.ReportDiagnostic(diagnostic));
//    }

//    private static void RegisterBindingDiagnostics(
//        IncrementalGeneratorInitializationContext context,
//        IncrementalValuesProvider<RequestHandlerBinderResult> bindResults)
//    {
//        IncrementalValuesProvider<Diagnostic> diagnostics = bindResults
//            .Where(static result => result.Diagnostic is not null)
//            .Select(static (result, _) => result.Diagnostic!);

//        context.RegisterSourceOutput(
//            diagnostics,
//            static (context, diagnostic) => context.ReportDiagnostic(diagnostic));
//    }

//    private static void RegisterRequestSources(
//        IncrementalGeneratorInitializationContext context,
//        IncrementalValuesProvider<RequestDescriptor> requests)
//    {
//        context.RegisterSourceOutput(
//            requests,
//            static (context, request) =>
//            {
//                string hintName = HintNameGenerator.CreateRequestHintName(request.RequestType);

//                string source = RequestEmitter.Emit(request);

//                context.AddSource(hintName, SourceText.From(source, Encoding.UTF8));
//            });
//    }

//    private static void RegisterCommonSources(
//        IncrementalGeneratorInitializationContext context,
//        IncrementalValuesProvider<RequestHandlerBinderPair> pairs)
//    {
//        IncrementalValueProvider<ImmutableArray<RequestHandlerBinderPair>> collectedPairs = pairs.Collect();

//        IncrementalValueProvider<bool> hasRequests =
//            collectedPairs.Select(static (items, _) => !items.IsDefaultOrEmpty);

//        context.RegisterSourceOutput(
//            hasRequests,
//            static (context, hasRequests) =>
//            {
//                if (!hasRequests)
//                {
//                    return;
//                }

//                string source = MediatorEmitter.Emit();

//                context.AddSource("Mediator.g.cs", SourceText.From(source, Encoding.UTF8));
//            });

//        context.RegisterSourceOutput(
//            collectedPairs,
//            static (context, pairs) =>
//            {
//                if (pairs.IsDefaultOrEmpty)
//                {
//                    return;
//                }

//                string source = DependencyInjectionEmitter.Emit(pairs);

//                context.AddSource(
//                    "ServiceCollectionExtensions.g.cs",
//                    SourceText.From(source, Encoding.UTF8));
//            });
//    }
//}