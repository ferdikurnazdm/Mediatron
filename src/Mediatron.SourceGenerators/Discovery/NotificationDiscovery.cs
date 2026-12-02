
using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers publicly accessible notification types.
/// </summary>
internal static class NotificationDiscovery
{
    private const string NotificationMetadataName = "Mediatron.INotification";
    private const string NotificationHandlerMetadataName = "Mediatron.INotificationHandler`1";

    private static readonly SymbolDisplayFormat TypeDisplayFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
            SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static bool IsCandidate(
        SyntaxNode node,
        CancellationToken cancellationToken) => node is TypeDeclarationSyntax;

    public static NotificationDescriptor? Discover(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken) => DiscoverWithDiagnostics(context, cancellationToken)?.Notification;

    public static NotificationDiscoveryResult? DiscoverWithDiagnostics(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetDeclaredSymbol(
            context.Node,
            cancellationToken) is not INamedTypeSymbol notificationType)
        {
            return null;
        }

        if (!IsSupportedNotificationType(notificationType) ||
            !IsPrimaryDeclaration(notificationType, context.Node))
        {
            return null;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        if (!ImplementsNotification(notificationType, compilation))
        {
            return null;
        }

        DiagnosticDescriptor? descriptor = ValidateNotificationType(notificationType);

        if (descriptor is not null)
        {
            return CreateFailure(descriptor, notificationType, context.Node);
        }

        return CreateSuccess(notificationType, compilation);
    }

    private static bool IsSupportedNotificationType(
        INamedTypeSymbol notificationType)
    {
        return !notificationType.IsAbstract &&
               !notificationType.IsRefLikeType &&
               notificationType.TypeKind is TypeKind.Class or TypeKind.Struct;
    }

    private static bool IsPrimaryDeclaration(
        INamedTypeSymbol notificationType,
        SyntaxNode node)
    {
        SyntaxReference? declaration =
            notificationType.DeclaringSyntaxReferences.FirstOrDefault();

        return declaration is null ||
               (declaration.SyntaxTree == node.SyntaxTree &&
                declaration.Span == node.Span);
    }

    private static bool ImplementsNotification(
        INamedTypeSymbol notificationType,
        Compilation compilation)
    {
        INamedTypeSymbol? notificationDefinition =
            compilation.GetTypeByMetadataName(NotificationMetadataName);

        if (notificationDefinition is null)
        {
            return false;
        }

        return notificationType.AllInterfaces.Any(
            interfaceType => SymbolEqualityComparer.Default.Equals(
                interfaceType,
                notificationDefinition));
    }

    private static DiagnosticDescriptor? ValidateNotificationType(
        INamedTypeSymbol notificationType)
    {
        if (notificationType.IsGenericType)
        {
            return DiagnosticDescriptors.GenericNotification;
        }

        if (!IsPubliclyAccessible(notificationType))
        {
            return DiagnosticDescriptors.NonPublicNotification;
        }

        return null;
    }

    private static bool IsPubliclyAccessible(INamedTypeSymbol type)
    {
        if (type.TypeKind == TypeKind.Error ||
            type.IsFileLocal ||
            type.DeclaredAccessibility != Accessibility.Public)
        {
            return false;
        }

        return type.ContainingType is null ||
               IsPubliclyAccessible(type.ContainingType);
    }

    private static NotificationDiscoveryResult? CreateSuccess(
        INamedTypeSymbol notificationType,
        Compilation compilation)
    {
        INamedTypeSymbol? handlerDefinition =
            compilation.GetTypeByMetadataName(NotificationHandlerMetadataName);

        if (handlerDefinition is null)
        {
            return null;
        }

        INamedTypeSymbol handlerType =
            handlerDefinition.Construct(notificationType);

        if (!TypeIdentity.IsSupported(handlerType))
        {
            return null;
        }

        string serviceIdentity = TypeIdentity.Create(
            handlerType,
            compilation);

        NotificationDescriptor notification = new(
            notificationType.ToDisplayString(TypeDisplayFormat),
            serviceIdentity);

        return NotificationDiscoveryResult.Success(notification);
    }

    private static NotificationDiscoveryResult CreateFailure(
        DiagnosticDescriptor descriptor,
        INamedTypeSymbol notificationType,
        SyntaxNode node)
    {
        Location location = GetDiagnosticLocation(node);

        Diagnostic diagnostic = Diagnostic.Create(
            descriptor,
            location,
            notificationType.ToDisplayString());

        return NotificationDiscoveryResult.Failure(diagnostic);
    }

    private static Location GetDiagnosticLocation(SyntaxNode node)
    {
        if (node is TypeDeclarationSyntax declaration)
        {
            return declaration.Identifier.GetLocation();
        }

        return node.GetLocation();
    }


}
