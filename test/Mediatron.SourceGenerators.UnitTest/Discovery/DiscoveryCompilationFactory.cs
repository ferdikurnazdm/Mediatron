
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

internal static class DiscoveryCompilationFactory
{
    private static readonly ImmutableArray<MetadataReference> References =
        CreateMetadataReferences();

    public static CSharpCompilation Create(string source, string filePath)
    {
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            new CSharpParseOptions(LanguageVersion.CSharp12),
            path: filePath);

        return CSharpCompilation.Create(
            "DiscoveryTestAssembly",
            new[] { syntaxTree },
            References,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }

    private static ImmutableArray<MetadataReference> CreateMetadataReferences()
    {
        string trustedAssemblies = (string)AppContext
            .GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;

        string coreAssemblyPath = typeof(IRequest).Assembly.Location;

        return trustedAssemblies
            .Split(Path.PathSeparator)
            .Append(coreAssemblyPath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();
    }
}
