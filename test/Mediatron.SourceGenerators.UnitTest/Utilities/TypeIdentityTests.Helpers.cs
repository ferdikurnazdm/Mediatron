namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed partial class TypeIdentityTests
{
    private static CSharpCompilation CreateCompilation(
        string firstType,
        string secondType,
        string assemblyName = "TypeIdentityTestAssembly")
    {
        string source = $$"""
            #nullable enable

            using System;
            using System.Collections.Generic;

            public class Container<T>
            {
                public class Response
                {
                }

                public class Nested<TValue>
                {
                }
            }

            public class Response
            {
            }

            public class TypeContainer
            {
                public {{firstType}} First => throw new NotImplementedException();

                public {{secondType}} Second => throw new NotImplementedException();
            }
            """;

        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            new CSharpParseOptions(LanguageVersion.CSharp12));

        return CSharpCompilation.Create(
            assemblyName,
            new[] { syntaxTree },
            GetMetadataReferences(),
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }

    private static ITypeSymbol GetPropertyType(
        Compilation compilation,
        string propertyName)
    {
        INamedTypeSymbol container = compilation
            .GetTypeByMetadataName("TypeContainer")!;

        IPropertySymbol property = container
            .GetMembers(propertyName)
            .OfType<IPropertySymbol>()
            .Single();

        return property.Type;
    }

    private static IEnumerable<MetadataReference> GetMetadataReferences()
    {
        string trustedAssemblies = (string)AppContext
            .GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;

        return trustedAssemblies
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path));
    }
}
