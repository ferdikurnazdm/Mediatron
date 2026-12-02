
using System.Collections.Immutable;

using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Discovers pipeline behaviors and validates their dependency injection registration compatibility.
/// </summary>
internal static class BehaviorDiscovery
{
    private const string VoidBehaviorMetadataName = "Mediatron.IPipelineBehavior`1";
    private const string ResponseBehaviorMetadataName = "Mediatron.IPipelineBehavior`2";

    /// <summary>
    /// Discovers pipeline behaviors declared by the specified syntax node.
    /// </summary>
    /// <param name="context">The generator syntax context.</param>
    /// <param name="cancellationToken">The token used to propagate cancellation notifications.</param>
    /// <returns>The discovered pipeline behaviors and diagnostics, if applicable.</returns>
    public static BehaviorDiscoveryResult? Discover(
        GeneratorSyntaxContext context,
        CancellationToken cancellationToken)
    {
        if (context.Node is not TypeDeclarationSyntax declaration)
        {
            return null;
        }

        if (context.SemanticModel.GetDeclaredSymbol(declaration, cancellationToken)
            is not INamedTypeSymbol implementationType)
        {
            return null;
        }

        if (implementationType.TypeKind != TypeKind.Class || implementationType.IsAbstract)
        {
            return null;
        }

        if (!IsPrimaryDeclaration(implementationType, declaration))
        {
            return null;
        }

        Compilation compilation = context.SemanticModel.Compilation;

        INamedTypeSymbol? voidBehaviorType =
            compilation.GetTypeByMetadataName(VoidBehaviorMetadataName);

        INamedTypeSymbol? responseBehaviorType =
            compilation.GetTypeByMetadataName(ResponseBehaviorMetadataName);

        ImmutableArray<INamedTypeSymbol> serviceTypes = implementationType.AllInterfaces
            .Where(serviceType =>
                IsPipelineBehavior(serviceType, voidBehaviorType, responseBehaviorType))
            .OrderBy(
                serviceType => serviceType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                StringComparer.Ordinal)
            .ToImmutableArray();

        if (serviceTypes.IsEmpty)
        {
            return null;
        }

        Location location = declaration.Identifier.GetLocation();

        if (!IsAccessible(implementationType, compilation))
        {
            Diagnostic diagnostic = Diagnostic.Create(
                DiagnosticDescriptors.InaccessiblePipelineBehavior,
                location,
                implementationType.ToDisplayString());

            return new BehaviorDiscoveryResult([], [diagnostic]);
        }

        ImmutableArray<BehaviorDescriptor>.Builder behaviors =
            ImmutableArray.CreateBuilder<BehaviorDescriptor>();

        ImmutableArray<Diagnostic>.Builder diagnostics =
            ImmutableArray.CreateBuilder<Diagnostic>();

        foreach (INamedTypeSymbol serviceType in serviceTypes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (implementationType.IsGenericType)
            {
                if (!IsValidOpenGenericBehavior(implementationType, serviceType))
                {
                    diagnostics.Add(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidOpenGenericPipelineBehavior,
                        location,
                        implementationType.ToDisplayString(),
                        serviceType.ToDisplayString()));

                    continue;
                }

                behaviors.Add(CreateOpenGenericDescriptor(implementationType, serviceType));

                continue;
            }

            if (!IsAccessible(serviceType, compilation))
            {
                diagnostics.Add(Diagnostic.Create(
                    DiagnosticDescriptors.InaccessiblePipelineBehavior,
                    location,
                    implementationType.ToDisplayString()));

                continue;
            }

            behaviors.Add(CreateClosedGenericDescriptor(implementationType, serviceType));
        }

        return new BehaviorDiscoveryResult(
            behaviors.ToImmutable(),
            diagnostics.ToImmutable());
    }

    /// <summary>
    /// Determines whether the specified declaration is the primary declaration of the type.
    /// </summary>
    private static bool IsPrimaryDeclaration(
        INamedTypeSymbol implementationType,
        TypeDeclarationSyntax declaration)
    {
        if (implementationType.DeclaringSyntaxReferences.Length == 0)
        {
            return false;
        }

        SyntaxReference primaryDeclaration = implementationType.DeclaringSyntaxReferences[0];

        return primaryDeclaration.SyntaxTree == declaration.SyntaxTree
            && primaryDeclaration.Span == declaration.Span;
    }

    /// <summary>
    /// Determines whether the specified interface represents a pipeline behavior contract.
    /// </summary>
    private static bool IsPipelineBehavior(
        INamedTypeSymbol serviceType,
        INamedTypeSymbol? voidBehaviorType,
        INamedTypeSymbol? responseBehaviorType)
    {
        INamedTypeSymbol originalDefinition = serviceType.OriginalDefinition;

        return SymbolEqualityComparer.Default.Equals(originalDefinition, voidBehaviorType)
            || SymbolEqualityComparer.Default.Equals(originalDefinition, responseBehaviorType);
    }

    /// <summary>
    /// Determines whether the specified type is accessible from generated code.
    /// </summary>
    private static bool IsAccessible(
        INamedTypeSymbol type,
        Compilation compilation)
    {
        INamedTypeSymbol? currentType = type;

        while (currentType is not null)
        {
            if (currentType.IsFileLocal)
            {
                return false;
            }

            currentType = currentType.ContainingType;
        }

        return compilation.IsSymbolAccessibleWithin(type, compilation.Assembly);
    }

    /// <summary>
    /// Determines whether an open generic behavior can be registered for its service type.
    /// </summary>
    private static bool IsValidOpenGenericBehavior(
        INamedTypeSymbol implementationType,
        INamedTypeSymbol serviceType)
    {
        if (implementationType.ContainingType?.IsGenericType == true)
        {
            return false;
        }

        if (implementationType.Arity != serviceType.Arity)
        {
            return false;
        }

        for (int index = 0; index < implementationType.TypeParameters.Length; index++)
        {
            ITypeParameterSymbol implementationParameter = implementationType.TypeParameters[index];
            ITypeSymbol serviceArgument = serviceType.TypeArguments[index];

            if (!SymbolEqualityComparer.Default.Equals(implementationParameter, serviceArgument))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Creates a descriptor for an open generic pipeline behavior.
    /// </summary>
    private static BehaviorDescriptor CreateOpenGenericDescriptor(
        INamedTypeSymbol implementationType,
        INamedTypeSymbol serviceType)
    {
        string serviceTypeName = serviceType.OriginalDefinition
            .ConstructUnboundGenericType()
            .ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        string implementationTypeName = implementationType.OriginalDefinition
            .ConstructUnboundGenericType()
            .ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return new BehaviorDescriptor(
            serviceTypeName,
            implementationTypeName,
            true);
    }

    /// <summary>
    /// Creates a descriptor for a closed generic pipeline behavior.
    /// </summary>
    private static BehaviorDescriptor CreateClosedGenericDescriptor(
        INamedTypeSymbol implementationType,
        INamedTypeSymbol serviceType)
    {
        string serviceTypeName =
            serviceType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        string implementationTypeName =
            implementationType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return new BehaviorDescriptor(
            serviceTypeName,
            implementationTypeName,
            false);
    }
}
