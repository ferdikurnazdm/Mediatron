
using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers notification handler implementations
/// for dependency injection registration.
/// </summary>
internal static class NotificationHandlerDiscovery
{
    private const string NotificationHandlerMetadataName = "Mediatron.INotificationHandler`1";

    private static readonly SymbolDisplayFormat TypeDisplayFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
            SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static bool IsCandidate(
        SyntaxNode node,
        CancellationToken cancellationToken) => node is TypeDeclarationSyntax;

    public static ImmutableArray<NotificationHandlerDescriptor> Discover(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken) is not INamedTypeSymbol handler)
        {
            return ImmutableArray<NotificationHandlerDescriptor>.Empty;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        if (!IsSupportedHandlerType(handler, compilation) || !IsPrimaryDeclaration(handler, context.Node))
        {
            return ImmutableArray<NotificationHandlerDescriptor>.Empty;
        }

        return DiscoverHandlerInterfaces(handler, compilation);
    }

    private static bool IsSupportedHandlerType(
        INamedTypeSymbol handler,
        Compilation compilation)
    {
        return handler.TypeKind == TypeKind.Class &&
               !handler.IsAbstract &&
               !handler.IsGenericType &&
               !handler.IsFileLocal &&
               TypeIdentity.IsSupported(handler) &&
               compilation.IsSymbolAccessibleWithin(handler, compilation.Assembly);
    }

    private static bool IsPrimaryDeclaration(
        INamedTypeSymbol handler,
        SyntaxNode node)
    {
        SyntaxReference? declaration = handler.DeclaringSyntaxReferences.FirstOrDefault();

        return declaration is null ||
               (declaration.SyntaxTree == node.SyntaxTree && declaration.Span == node.Span);
    }

    private static ImmutableArray<NotificationHandlerDescriptor> DiscoverHandlerInterfaces(
        INamedTypeSymbol handler,
        Compilation compilation)
    {
        INamedTypeSymbol? handlerDefinition =
            compilation.GetTypeByMetadataName(NotificationHandlerMetadataName);

        if (handlerDefinition is null)
        {
            return ImmutableArray<NotificationHandlerDescriptor>.Empty;
        }

        ImmutableArray<NotificationHandlerDescriptor>.Builder handlers =
            ImmutableArray.CreateBuilder<NotificationHandlerDescriptor>();

        foreach (INamedTypeSymbol handlerInterface in handler.AllInterfaces)
        {
            if (!IsHandlerInterface(handlerInterface, handlerDefinition))
            {
                continue;
            }

            if (!IsSupportedHandlerInterface(handlerInterface, compilation))
            {
                continue;
            }

            handlers.Add(CreateHandlerDescriptor(handler, handlerInterface, compilation));
        }

        return handlers.ToImmutable();
    }

    private static bool IsHandlerInterface(
        INamedTypeSymbol handlerInterface,
        INamedTypeSymbol handlerDefinition)
    {
        return SymbolEqualityComparer.Default.Equals(
            handlerInterface.OriginalDefinition,
            handlerDefinition);
    }

    private static bool IsSupportedHandlerInterface(
        INamedTypeSymbol handlerInterface,
        Compilation compilation)
    {
        return TypeIdentity.IsSupported(handlerInterface) &&
               compilation.IsSymbolAccessibleWithin(handlerInterface, compilation.Assembly);
    }

    private static NotificationHandlerDescriptor CreateHandlerDescriptor(
        INamedTypeSymbol handler,
        INamedTypeSymbol handlerInterface,
        Compilation compilation)
    {
        string serviceIdentity = TypeIdentity.Create(handlerInterface, compilation);

        return new NotificationHandlerDescriptor(
            handlerInterface.ToDisplayString(TypeDisplayFormat),
            handler.ToDisplayString(TypeDisplayFormat),
            serviceIdentity);
    }
}
