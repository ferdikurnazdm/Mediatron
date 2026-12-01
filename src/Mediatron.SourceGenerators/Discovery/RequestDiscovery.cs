using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers publicly accessible request types implementing
/// <c>IRequest&lt;TResponse&gt;</c>.
/// </summary>
internal static class RequestDiscovery
{
    private const string RequestMetadataName = "Mediatron.IRequest`1";

    private const string VoidRequestMetadataName = "Mediatron.IRequest";

    private static readonly SymbolDisplayFormat TypeDisplayFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithMiscellaneousOptions(
            SymbolDisplayFormat.FullyQualifiedFormat.MiscellaneousOptions |
            SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static bool IsCandidate(
        SyntaxNode node,
        CancellationToken cancellationToken) => node is TypeDeclarationSyntax;

    public static RequestModel? Discover(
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

        if (!IsSupportedRequestType(requestType))
        {
            return null;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        INamedTypeSymbol[] responseInterfaces = GetResponseInterfaces(requestType, compilation);

        if (responseInterfaces.Length == 0 || !IsPrimaryDeclaration(requestType, context.Node))
        {
            return null;
        }

        DiagnosticDescriptor? requestDiagnostic = ValidateRequestType(
            requestType,
            responseInterfaces,
            compilation);

        if (requestDiagnostic is not null)
        {
            return CreateFailure(
                requestDiagnostic,
                requestType,
                context.Node);
        }

        ITypeSymbol responseType = responseInterfaces[0]
            .TypeArguments[0];

        if (ContainsErrorType(responseType))
        {
            return null;
        }

        return !IsPubliclyAccessible(responseType)
            ? CreateFailure(
                DiagnosticDescriptors.NonPublicResponse,
                requestType,
                context.Node)
            : CreateSuccess(requestType, responseType);
    }

    private static bool IsSupportedRequestType(INamedTypeSymbol requestType)
    {
        return !requestType.IsAbstract &&
               !requestType.IsRefLikeType &&
               requestType.TypeKind is TypeKind.Class or TypeKind.Struct;
    }

    private static INamedTypeSymbol[] GetResponseInterfaces(
        INamedTypeSymbol requestType,
        Compilation compilation)
    {
        INamedTypeSymbol? requestDefinition = compilation
            .GetTypeByMetadataName(RequestMetadataName);

        return requestDefinition is null
            ? Array.Empty<INamedTypeSymbol>()
            : requestType.AllInterfaces
            .Where(interfaceType => IsMatchingInterface(
                interfaceType.OriginalDefinition,
                requestDefinition))
            .ToArray();
    }

    private static bool IsMatchingInterface(
        INamedTypeSymbol interfaceType,
        INamedTypeSymbol interfaceDefinition)
            => SymbolEqualityComparer.Default.Equals(interfaceType, interfaceDefinition);

    private static bool IsPrimaryDeclaration(INamedTypeSymbol requestType, SyntaxNode node)
    {
        SyntaxReference? declaration = requestType.DeclaringSyntaxReferences.FirstOrDefault();

        return declaration is null ||
               (declaration.SyntaxTree == node.SyntaxTree && declaration.Span == node.Span);
    }

    private static DiagnosticDescriptor? ValidateRequestType(
        INamedTypeSymbol requestType,
        INamedTypeSymbol[] responseInterfaces,
        Compilation compilation)
    {
        if (responseInterfaces.Length > 1)
        {
            return DiagnosticDescriptors.MultipleResponseInterfaces;
        }

        if (ImplementsVoidRequest(requestType, compilation))
        {
            return DiagnosticDescriptors.ConflictingRequestInterfaces;
        }

        if (!IsPublicRequest(requestType))
        {
            return DiagnosticDescriptors.NonPublicRequest;
        }

        if (requestType.IsGenericType)
        {
            return DiagnosticDescriptors.GenericRequest;
        }

        return requestType.ContainingType is not null ? DiagnosticDescriptors.NestedRequest : null;
    }

    private static bool ImplementsVoidRequest(INamedTypeSymbol requestType, Compilation compilation)
    {
        INamedTypeSymbol? voidRequestDefinition = compilation
            .GetTypeByMetadataName(VoidRequestMetadataName);

        return voidRequestDefinition is not null &&
               requestType.AllInterfaces.Any(interfaceType => IsMatchingInterface(
                   interfaceType,
                   voidRequestDefinition));
    }

    private static bool IsPublicRequest(INamedTypeSymbol requestType)
        => !requestType.IsFileLocal &&
            requestType.DeclaredAccessibility == Accessibility.Public;

    private static RequestDiscoveryResult CreateSuccess(
        INamedTypeSymbol requestType,
        ITypeSymbol responseType)
    {
        RequestModel request = new(
            requestType.ToDisplayString(TypeDisplayFormat),
            responseType.ToDisplayString(TypeDisplayFormat));

        return RequestDiscoveryResult.Success(request);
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
        => node is TypeDeclarationSyntax declaration
            ? declaration.Identifier.GetLocation()
            : node.GetLocation();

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
        => type.ContainingType is null || IsPubliclyAccessible(type.ContainingType);

    private static bool ContainsErrorType(ITypeSymbol type)
    {
        return type.TypeKind == TypeKind.Error || type switch
        {
            IArrayTypeSymbol arrayType => ContainsErrorType(arrayType.ElementType),

            INamedTypeSymbol namedType => ContainsNamedTypeError(namedType),

            _ => false
        };
    }

    private static bool ContainsNamedTypeError(INamedTypeSymbol type)
        => type.TypeArguments.Any(ContainsErrorType) ||
          (type.ContainingType is not null && ContainsErrorType(type.ContainingType));
}
