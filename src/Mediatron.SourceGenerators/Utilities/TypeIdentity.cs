using System.Globalization;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Utilities;

/// <summary>
/// Creates canonical type identities for request-handler matching.
/// </summary>
internal static class TypeIdentity
{
    public static string Create(ITypeSymbol type, Compilation compilation)
    {
        if (type.TypeKind == TypeKind.Dynamic)
        {
            return Create(
                compilation.GetSpecialType(SpecialType.System_Object),
                compilation);
        }

        if (type is IArrayTypeSymbol arrayType)
        {
            return CreateArrayIdentity(arrayType, compilation);
        }

        if (type is INamedTypeSymbol namedType)
        {
            return CreateNamedTypeIdentity(namedType, compilation);
        }

        throw new NotSupportedException(
            $"Type '{type.ToDisplayString()}' is not supported.");
    }

    public static bool IsSupported(ITypeSymbol type)
    {
        if (type.TypeKind == TypeKind.Error)
        {
            return false;
        }

        if (type.TypeKind == TypeKind.Dynamic)
        {
            return true;
        }

        if (type is IArrayTypeSymbol arrayType)
        {
            return IsSupported(arrayType.ElementType);
        }

        if (type is INamedTypeSymbol namedType)
        {
            return IsSupportedNamedType(namedType);
        }

        return false;
    }

    private static bool IsSupportedNamedType(INamedTypeSymbol type)
    {
        return type.ContainingAssembly is not null &&
               !type.IsUnboundGenericType &&
               (type.ContainingType is null || IsSupported(type.ContainingType)) &&
               type.TypeArguments.All(IsSupported);
    }

    private static string CreateArrayIdentity(
        IArrayTypeSymbol arrayType,
        Compilation compilation)
    {
        string elementIdentity = Create(arrayType.ElementType, compilation);

        string rank = arrayType.Rank.ToString(CultureInfo.InvariantCulture);

        return $"Array({rank},{arrayType.IsSZArray},{elementIdentity})";
    }

    private static string CreateNamedTypeIdentity(
        INamedTypeSymbol type,
        Compilation compilation)
    {
        if (type.IsTupleType && type.TupleUnderlyingType is INamedTypeSymbol underlyingType)
        {
            type = underlyingType;
        }

        if (type.IsNativeIntegerType)
        {
            type = compilation.GetSpecialType(type.SpecialType);
        }

        string typeIdentity = GetMetadataIdentity(type, compilation);

        if (type.TypeArguments.IsDefaultOrEmpty)
        {
            return typeIdentity;
        }

        IEnumerable<string> argumentIdentities = type.TypeArguments
            .Select(argument => Create(argument, compilation));

        return $"{typeIdentity}<{string.Join(",", argumentIdentities)}>";
    }

    private static string GetMetadataIdentity(
        INamedTypeSymbol type,
        Compilation compilation)
    {
        if (type.ContainingType is not null)
        {
            string containingIdentity = Create(type.ContainingType, compilation);

            return $"{containingIdentity}+{type.MetadataName}";
        }

        string assemblyName = type.ContainingAssembly.Identity.ToString();

        if (type.ContainingNamespace.IsGlobalNamespace)
        {
            return $"[{assemblyName}]{type.MetadataName}";
        }

        string namespaceName = type.ContainingNamespace.ToDisplayString();

        return $"[{assemblyName}]{namespaceName}.{type.MetadataName}";
    }
}
