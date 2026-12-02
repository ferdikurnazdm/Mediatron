using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers publicly accessible requests with or without a response.
/// Supports both top-level and nested request types.
/// </summary>
internal static class RequestDiscovery
{
    private const string RequestMetadataName = "Mediatron.IRequest";

    private const string ResponseRequestMetadataName = "Mediatron.IRequest`1";

    private const string RequestHandlerMetadataName = "Mediatron.IRequestHandler`1";

    private const string ResponseHandlerMetadataName = "Mediatron.IRequestHandler`2";

    private static readonly SymbolDisplayFormat TypeDisplayFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
            SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static bool IsCandidate(SyntaxNode node, CancellationToken cancellationToken)
        => node is TypeDeclarationSyntax;

    public static RequestDescriptor? Discover(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
            => DiscoverWithDiagnostics(context, cancellationToken)?.Request;

    public static RequestDiscoveryResult? DiscoverWithDiagnostics(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetDeclaredSymbol(
            context.Node,
            cancellationToken) is not INamedTypeSymbol requestType)
        {
            return null;
        }

        if (!IsSupportedRequestType(requestType) ||
            !IsPrimaryDeclaration(requestType, context.Node))
        {
            return null;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        bool implementsVoidRequest = ImplementsVoidRequest(requestType, compilation);

        INamedTypeSymbol[] responseInterfaces = GetResponseInterfaces(requestType, compilation);

        if (!implementsVoidRequest && responseInterfaces.Length == 0)
        {
            return null;
        }

        DiagnosticDescriptor? requestDiagnostic = ValidateRequestType(
            requestType,
            implementsVoidRequest,
            responseInterfaces.Length);

        if (requestDiagnostic is not null)
        {
            return CreateFailure(requestDiagnostic, requestType, context.Node);
        }

        if (implementsVoidRequest)
        {
            return CreateSuccess(requestType, null, compilation);
        }

        ITypeSymbol responseType = responseInterfaces[0].TypeArguments[0];

        return DiscoverResponseRequest(
            requestType,
            responseType,
            context.Node,
            compilation);
    }

    private static RequestDiscoveryResult? DiscoverResponseRequest(
        INamedTypeSymbol requestType,
        ITypeSymbol responseType,
        SyntaxNode node,
        Compilation compilation)
    {
        if (ContainsErrorType(responseType))
        {
            return null;
        }

        if (!IsPubliclyAccessible(responseType))
        {
            return CreateFailure(DiagnosticDescriptors.NonPublicResponse, requestType, node);
        }

        return CreateSuccess(requestType, responseType, compilation);
    }

    private static bool IsSupportedRequestType(INamedTypeSymbol requestType)
    {
        return !requestType.IsAbstract &&
               !requestType.IsRefLikeType &&
               requestType.TypeKind is TypeKind.Class or TypeKind.Struct;
    }

    private static bool IsPrimaryDeclaration(INamedTypeSymbol requestType, SyntaxNode node)
    {
        SyntaxReference? declaration = requestType.DeclaringSyntaxReferences.FirstOrDefault();

        return declaration is null ||
               (declaration.SyntaxTree == node.SyntaxTree && declaration.Span == node.Span);
    }

    private static bool ImplementsVoidRequest(INamedTypeSymbol requestType, Compilation compilation)
    {
        INamedTypeSymbol? requestDefinition = compilation.GetTypeByMetadataName(RequestMetadataName);

        if (requestDefinition is null)
        {
            return false;
        }

        return requestType.AllInterfaces.Any(
            interfaceType => SymbolEqualityComparer.Default.Equals(interfaceType, requestDefinition));
    }

    private static INamedTypeSymbol[] GetResponseInterfaces(
        INamedTypeSymbol requestType,
        Compilation compilation)
    {
        INamedTypeSymbol? requestDefinition = compilation.GetTypeByMetadataName(ResponseRequestMetadataName);

        if (requestDefinition is null)
        {
            return Array.Empty<INamedTypeSymbol>();
        }

        return requestType.AllInterfaces
            .Where(interfaceType => SymbolEqualityComparer.Default.Equals(
                interfaceType.OriginalDefinition,
                requestDefinition))
            .ToArray();
    }

    private static DiagnosticDescriptor? ValidateRequestType(
        INamedTypeSymbol requestType,
        bool implementsVoidRequest,
        int responseInterfaceCount)
    {
        if (responseInterfaceCount > 1)
        {
            return DiagnosticDescriptors.MultipleResponseInterfaces;
        }

        if (implementsVoidRequest && responseInterfaceCount > 0)
        {
            return DiagnosticDescriptors.ConflictingRequestInterfaces;
        }

        if (requestType.IsGenericType)
        {
            return DiagnosticDescriptors.GenericRequest;
        }

        if (!IsPubliclyAccessible(requestType))
        {
            return DiagnosticDescriptors.NonPublicRequest;
        }

        return null;
    }

    private static RequestDiscoveryResult? CreateSuccess(
        INamedTypeSymbol requestType,
        ITypeSymbol? responseType,
        Compilation compilation)
    {
        INamedTypeSymbol? handlerType = GetHandlerType(
            requestType,
            responseType,
            compilation);

        if (handlerType is null || !TypeIdentity.IsSupported(handlerType))
        {
            return null;
        }

        string serviceIdentity = TypeIdentity.Create(handlerType, compilation);

        Location location = requestType.Locations
            .FirstOrDefault(static location => location.IsInSource) ?? Location.None;

        RequestDescriptor request = new(
            requestType.ToDisplayString(TypeDisplayFormat),
            responseType?.ToDisplayString(TypeDisplayFormat),
            serviceIdentity);

        return RequestDiscoveryResult.Success(request, location);
    }

    private static INamedTypeSymbol? GetHandlerType(
        INamedTypeSymbol requestType,
        ITypeSymbol? responseType,
        Compilation compilation)
    {
        if (responseType is null)
        {
            INamedTypeSymbol? handlerDefinition =
                compilation.GetTypeByMetadataName(RequestHandlerMetadataName);

            return handlerDefinition?.Construct(requestType);
        }

        INamedTypeSymbol? responseHandlerDefinition =
            compilation.GetTypeByMetadataName(ResponseHandlerMetadataName);

        return responseHandlerDefinition?.Construct(requestType, responseType);
    }

    private static RequestDiscoveryResult CreateFailure(
        DiagnosticDescriptor descriptor,
        INamedTypeSymbol requestType,
        SyntaxNode node)
    {
        Location location = GetDiagnosticLocation(node);

        Diagnostic diagnostic = Diagnostic.Create(
            descriptor,
            location,
            requestType.ToDisplayString());

        return RequestDiscoveryResult.Failure(diagnostic);
    }

    private static Location GetDiagnosticLocation(SyntaxNode node)
    {
        if (node is TypeDeclarationSyntax declaration)
        {
            return declaration.Identifier.GetLocation();
        }

        return node.GetLocation();
    }

    private static bool IsPubliclyAccessible(ITypeSymbol type)
    {
        return type switch
        {
            IArrayTypeSymbol arrayType => IsPubliclyAccessible(arrayType.ElementType),
            INamedTypeSymbol namedType => IsPubliclyAccessibleNamedType(namedType),
            _ => type.TypeKind == TypeKind.Dynamic
        };
    }

    private static bool IsPubliclyAccessibleNamedType(INamedTypeSymbol type)
    {
        return type.TypeKind != TypeKind.Error &&
               !type.IsFileLocal &&
               type.DeclaredAccessibility == Accessibility.Public &&
               IsContainingTypePubliclyAccessible(type) &&
               type.TypeArguments.All(IsPubliclyAccessible);
    }

    private static bool IsContainingTypePubliclyAccessible(INamedTypeSymbol type)
    {
        return type.ContainingType is null ||
               IsPubliclyAccessible(type.ContainingType);
    }

    private static bool ContainsErrorType(ITypeSymbol type)
    {
        if (type.TypeKind == TypeKind.Error)
        {
            return true;
        }

        return type switch
        {
            IArrayTypeSymbol arrayType => ContainsErrorType(arrayType.ElementType),
            INamedTypeSymbol namedType => ContainsNamedTypeError(namedType),
            _ => false
        };
    }

    private static bool ContainsNamedTypeError(INamedTypeSymbol type)
    {
        return type.TypeArguments.Any(ContainsErrorType) ||
               (type.ContainingType is not null && ContainsErrorType(type.ContainingType));
    }
}