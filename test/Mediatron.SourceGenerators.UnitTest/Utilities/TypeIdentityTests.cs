using FluentAssertions;

using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed class TypeIdentityTests
{
    [Theory]
    [InlineData("string", "string?")]
    [InlineData("object", "dynamic")]
    [InlineData("nint", "System.IntPtr")]
    [InlineData("nuint", "System.UIntPtr")]
    [InlineData("int", "System.Int32")]
    [InlineData("List<string>", "List<string?>")]
    [InlineData("List<object>", "List<dynamic>")]
    [InlineData("string[]", "string?[]")]
    [InlineData("string[]", "string[]?")]
    [InlineData("object[]", "dynamic[]")]
    [InlineData("(int Id, string Name)", "(int X, string Y)")]
    [InlineData("(int Id, string Name)", "System.ValueTuple<int, string>")]
    [InlineData("List<(int Id, string Name)>", "List<(int X, string Y)>")]
    [InlineData("Dictionary<string, List<object>>", "Dictionary<string?, List<dynamic>>")]
    [InlineData("Container<string>.Response", "Container<string?>.Response")]
    public void Create_WhenTypesHaveEquivalentIdentities_ReturnsSameIdentity(
        string firstType,
        string secondType)
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation(firstType, secondType);

        ITypeSymbol firstSymbol = GetPropertyType(compilation, "First");
        ITypeSymbol secondSymbol = GetPropertyType(compilation, "Second");

        // Act
        string firstIdentity = TypeIdentity.Create(firstSymbol, compilation);
        string secondIdentity = TypeIdentity.Create(secondSymbol, compilation);

        // Assert
        _ = firstIdentity.Should().Be(secondIdentity);
    }

    [Theory]
    [InlineData("int", "long")]
    [InlineData("int", "int?")]
    [InlineData("int[]", "int[,]")]
    [InlineData("int[]", "long[]")]
    [InlineData("int[]", "int[][]")]
    [InlineData("List<int>", "List<string>")]
    [InlineData("List<int>", "List<int?>")]
    [InlineData("List<int>", "IEnumerable<int>")]
    [InlineData("Dictionary<string, int>", "Dictionary<int, string>")]
    [InlineData("(int Id, string Name)", "(string Id, int Name)")]
    [InlineData("(int Id, string Name)", "(int Id, string Name, bool Active)")]
    [InlineData("Container<int>.Response", "Container<string>.Response")]
    [InlineData("Container<int>.Nested<string>", "Container<string>.Nested<int>")]
    public void Create_WhenTypesHaveDifferentIdentities_ReturnsDifferentIdentities(
        string firstType,
        string secondType)
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation(firstType, secondType);

        ITypeSymbol firstSymbol = GetPropertyType(compilation, "First");
        ITypeSymbol secondSymbol = GetPropertyType(compilation, "Second");

        // Act
        string firstIdentity = TypeIdentity.Create(firstSymbol, compilation);
        string secondIdentity = TypeIdentity.Create(secondSymbol, compilation);

        // Assert
        _ = firstIdentity.Should().NotBe(secondIdentity);
    }

    [Theory]
    [InlineData("int")]
    [InlineData("string?")]
    [InlineData("dynamic")]
    [InlineData("int?")]
    [InlineData("int[]")]
    [InlineData("int[,]")]
    [InlineData("List<string?>")]
    [InlineData("Dictionary<string, List<int>>")]
    [InlineData("(int Id, string Name)")]
    [InlineData("Container<int>.Response")]
    [InlineData("Container<int>.Nested<string>")]
    public void IsSupported_WhenTypeIsSupported_ReturnsTrue(string type)
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation(type, type);

        ITypeSymbol symbol = GetPropertyType(compilation, "First");

        // Act
        bool result = TypeIdentity.IsSupported(symbol);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Theory]
    [InlineData("MissingType")]
    [InlineData("MissingType[]")]
    [InlineData("List<MissingType>")]
    [InlineData("Container<MissingType>.Response")]
    public void IsSupported_WhenTypeContainsErrorType_ReturnsFalse(string type)
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation(type, type);

        ITypeSymbol symbol = GetPropertyType(compilation, "First");

        // Act
        bool result = TypeIdentity.IsSupported(symbol);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void IsSupported_WhenTypeIsGenericParameter_ReturnsFalse()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation("int", "int");

        INamedTypeSymbol container = compilation
            .GetTypeByMetadataName("Container`1")!;

        ITypeSymbol symbol = container.TypeParameters[0];

        // Act
        bool result = TypeIdentity.IsSupported(symbol);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void IsSupported_WhenTypeIsOpenGenericType_ReturnsFalse()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation("int", "int");

        INamedTypeSymbol symbol = compilation
            .GetTypeByMetadataName("Container`1")!;

        // Act
        bool result = TypeIdentity.IsSupported(symbol);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void IsSupported_WhenTypeIsUnboundGenericType_ReturnsFalse()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation("int", "int");

        INamedTypeSymbol container = compilation
            .GetTypeByMetadataName("Container`1")!;

        INamedTypeSymbol symbol = container.ConstructUnboundGenericType();

        // Act
        bool result = TypeIdentity.IsSupported(symbol);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Create_WhenTypeIsGenericParameter_ThrowsNotSupportedException()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation("int", "int");

        INamedTypeSymbol container = compilation
            .GetTypeByMetadataName("Container`1")!;

        ITypeSymbol symbol = container.TypeParameters[0];

        // Act
        Action action = () => TypeIdentity.Create(symbol, compilation);

        // Assert
        _ = action.Should().Throw<NotSupportedException>();
    }

    [Fact]
    public void Create_WhenCalledMultipleTimes_ReturnsSameIdentity()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation(
            "Dictionary<string, List<int?>>",
            "int");

        ITypeSymbol symbol = GetPropertyType(compilation, "First");

        // Act
        string firstIdentity = TypeIdentity.Create(symbol, compilation);
        string secondIdentity = TypeIdentity.Create(symbol, compilation);

        // Assert
        _ = firstIdentity.Should().Be(secondIdentity);
    }

    [Fact]
    public void Create_WhenTypesBelongToDifferentAssemblies_ReturnsDifferentIdentities()
    {
        // Arrange
        CSharpCompilation firstCompilation = CreateCompilation(
            "Response",
            "int",
            "FirstAssembly");

        CSharpCompilation secondCompilation = CreateCompilation(
            "Response",
            "int",
            "SecondAssembly");

        ITypeSymbol firstSymbol = GetPropertyType(firstCompilation, "First");
        ITypeSymbol secondSymbol = GetPropertyType(secondCompilation, "First");

        // Act
        string firstIdentity = TypeIdentity.Create(firstSymbol, firstCompilation);
        string secondIdentity = TypeIdentity.Create(secondSymbol, secondCompilation);

        // Assert
        _ = firstIdentity.Should().NotBe(secondIdentity);
    }

    [Fact]
    public void Create_WhenTypesBelongToEquivalentCompilations_ReturnsSameIdentity()
    {
        // Arrange
        CSharpCompilation firstCompilation = CreateCompilation(
            "Response",
            "int");

        CSharpCompilation secondCompilation = CreateCompilation(
            "Response",
            "int");

        ITypeSymbol firstSymbol = GetPropertyType(firstCompilation, "First");
        ITypeSymbol secondSymbol = GetPropertyType(secondCompilation, "First");

        // Act
        string firstIdentity = TypeIdentity.Create(firstSymbol, firstCompilation);
        string secondIdentity = TypeIdentity.Create(secondSymbol, secondCompilation);

        // Assert
        _ = firstIdentity.Should().Be(secondIdentity);
    }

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
