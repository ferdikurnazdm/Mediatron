using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers request handler implementations for dependency injection registration.
/// </summary>
internal static class HandlerDiscovery
{
    private const string RequestHandlerMetadataName = "Mediatron.IRequestHandler`1";

    private const string ResponseHandlerMetadataName = "Mediatron.IRequestHandler`2";

    private static readonly SymbolDisplayFormat TypeDisplayFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
            SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static bool IsCandidate(SyntaxNode node, CancellationToken cancellationToken)
        => node is TypeDeclarationSyntax;

    public static ImmutableArray<HandlerDescriptor> Discover(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetDeclaredSymbol(
            context.Node,
            cancellationToken) is not INamedTypeSymbol handler)
        {
            return ImmutableArray<HandlerDescriptor>.Empty;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        if (!IsSupportedHandlerType(handler, compilation) ||
            !IsPrimaryDeclaration(handler, context.Node))
        {
            return ImmutableArray<HandlerDescriptor>.Empty;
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

    private static bool IsPrimaryDeclaration(INamedTypeSymbol handler, SyntaxNode node)
    {
        SyntaxReference? declaration = handler.DeclaringSyntaxReferences.FirstOrDefault();

        return declaration is null ||
               (declaration.SyntaxTree == node.SyntaxTree && declaration.Span == node.Span);
    }

    private static ImmutableArray<HandlerDescriptor> DiscoverHandlerInterfaces(
        INamedTypeSymbol handler,
        Compilation compilation)
    {
        INamedTypeSymbol? requestHandlerDefinition =
            compilation.GetTypeByMetadataName(RequestHandlerMetadataName);

        INamedTypeSymbol? responseHandlerDefinition =
            compilation.GetTypeByMetadataName(ResponseHandlerMetadataName);

        ImmutableArray<HandlerDescriptor>.Builder handlers =
            ImmutableArray.CreateBuilder<HandlerDescriptor>();

        foreach (INamedTypeSymbol handlerInterface in handler.AllInterfaces)
        {
            if (!IsHandlerInterface(handlerInterface, requestHandlerDefinition, responseHandlerDefinition))
            {
                continue;
            }

            if (!IsSupportedHandlerInterface(handlerInterface, compilation))
            {
                continue;
            }

            handlers.Add(CreateHandlerModel(handler, handlerInterface, compilation));
        }

        return handlers.ToImmutable();
    }

    private static bool IsSupportedHandlerInterface(
        INamedTypeSymbol handlerInterface,
        Compilation compilation)
    {
        return TypeIdentity.IsSupported(handlerInterface) &&
               compilation.IsSymbolAccessibleWithin(handlerInterface, compilation.Assembly);
    }

    private static bool IsHandlerInterface(
        INamedTypeSymbol handlerInterface,
        INamedTypeSymbol? requestHandlerDefinition,
        INamedTypeSymbol? responseHandlerDefinition)
    {
        INamedTypeSymbol originalDefinition = handlerInterface.OriginalDefinition;

        return IsMatchingInterface(originalDefinition, requestHandlerDefinition) ||
               IsMatchingInterface(originalDefinition, responseHandlerDefinition);
    }

    private static bool IsMatchingInterface(
        INamedTypeSymbol interfaceType,
        INamedTypeSymbol? interfaceDefinition)
    {
        return interfaceDefinition is not null &&
               SymbolEqualityComparer.Default.Equals(interfaceType, interfaceDefinition);
    }

    private static HandlerDescriptor CreateHandlerModel(
        INamedTypeSymbol handler,
        INamedTypeSymbol handlerInterface,
        Compilation compilation)
    {
        string serviceIdentity = TypeIdentity.Create(handlerInterface, compilation);

        return new HandlerDescriptor(
            handlerInterface.ToDisplayString(TypeDisplayFormat),
            handler.ToDisplayString(TypeDisplayFormat),
            serviceIdentity);
    }
}
