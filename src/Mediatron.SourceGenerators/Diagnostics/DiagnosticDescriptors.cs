
using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Diagnostics;

/// <summary>
/// Defines diagnostics reported by the Mediatron source generator.
/// </summary>
internal static class DiagnosticDescriptors
{
    private const string Category = "Mediatron.SourceGenerators";

    public static readonly DiagnosticDescriptor NonPublicRequest = new(
        id: "MED001",
        title: "Request type is not publicly accessible",
        messageFormat: "Request '{0}' must be publicly accessible",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor NonPublicResponse = new(
        id: "MED002",
        title: "Response type is not publicly accessible",
        messageFormat: "Request '{0}' has a response type that is not publicly accessible",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor MultipleResponseInterfaces = new(
        id: "MED003",
        title: "Multiple response interfaces detected",
        messageFormat: "Request '{0}' implements multiple IRequest<TResponse> interfaces",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor GenericRequest = new(
        id: "MED004",
        title: "Generic request is not supported",
        messageFormat: "Generic request '{0}' is not supported",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ConflictingRequestInterfaces = new(
        id: "MED006",
        title: "Conflicting request interfaces detected",
        messageFormat: "Request '{0}' implements both IRequest and IRequest<TResponse>",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor MissingRequestHandler = new(
        id: "MED007",
        title: "Request handler not found",
        messageFormat: "No handler found for request '{0}'",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor MultipleRequestHandlers = new(
        id: "MED008",
        title: "Multiple request handlers found",
        messageFormat: "Multiple handlers found for request '{0}': {1}",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor NonPublicNotification = new(
        id: "MED009",
        title: "Notification type is not publicly accessible",
        messageFormat: "Notification '{0}' must be publicly accessible",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor GenericNotification = new(
        id: "MED010",
        title: "Generic notification is not supported",
        messageFormat: "Generic notification '{0}' is not supported",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InaccessiblePipelineBehavior = new(
        id: "MED011",
        title: "Pipeline behavior type is not accessible",
        messageFormat: "Pipeline behavior '{0}' must be accessible from generated code",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidOpenGenericPipelineBehavior = new(
        id: "MED012",
        title: "Invalid open generic pipeline behavior",
        messageFormat: "Open generic pipeline behavior '{0}' cannot be registered for service '{1}'",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}