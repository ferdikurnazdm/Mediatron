using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class IncrementalGeneratorTests
{
    [Fact]
    public void Generate_UnchangedCompilation_ProducesIdenticalSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper.CreateCompilation(source);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        var firstSource = GetGeneratedSource(driver);

        // Act
        driver = RunGenerator(driver, compilation);

        var secondSource = GetGeneratedSource(driver);

        // Assert
        _ = secondSource.Should().Be(firstSource);
    }

    [Fact]
    public void Generate_NewRequestAdded_GeneratesAdditionalExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        const string additionalSource = """
            using Mediatron;

            namespace Sample;

            public sealed record UpdateProductCommand
                : IRequest<bool>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = AddSource(
            compilation,
            additionalSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "global::Sample.CreateProductCommand request");

        _ = source.Should().Contain(
            "global::Sample.UpdateProductCommand request");

        _ = GetGeneratedMethods(driver).Should().HaveCount(2);
    }

    [Fact]
    public void Generate_ExistingRequestRemoved_RemovesCorrespondingExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record UpdateProductCommand
                : IRequest<bool>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "global::Sample.CreateProductCommand request");

        _ = source.Should().NotContain(
            "global::Sample.UpdateProductCommand request");

        _ = GetGeneratedMethods(driver).Should().ContainSingle();
    }

    [Fact]
    public void Generate_AllRequestsRemoved_ProducesNoSource()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            namespace Sample;

            public sealed class Product
            {
            }
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        _ = driver.GetRunResult()
            .GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_ResponseTypeChanged_UpdatesExtensionReturnType()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<string>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "Task<string> SendAsync(");

        _ = source.Should().Contain(
            "mediator.SendAsync<global::Sample.ProductQuery, string>(");

        _ = source.Should().NotContain(
            "Task<int> SendAsync(");

        _ = GetGeneratedMethods(driver).Should().ContainSingle();
    }

    [Fact]
    public void Generate_ResponseNullabilityChanged_UpdatesNullableAnnotation()
    {
        // Arrange
        const string initialSource = """
            #nullable enable

            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery
                : IRequest<string>;
            """;

        const string updatedSource = """
            #nullable enable

            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery
                : IRequest<string?>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "Task<string?> SendAsync(");

        _ = source.Should().NotContain(
            "Task<string> SendAsync(");
    }

    [Fact]
    public void Generate_PublicRequestChangedToInternal_RemovesExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            internal sealed record ProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        _ = driver.GetRunResult()
            .GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_InternalRequestChangedToPublic_GeneratesExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            internal sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "global::Sample.ProductQuery request");

        _ = source.Should().Contain(
            "Task<int> SendAsync(");

        _ = GetGeneratedMethods(driver).Should().ContainSingle();
    }

    [Fact]
    public void Generate_RequestNameChanged_UpdatesExtensionParameter()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record GetProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "global::Sample.GetProductQuery request");

        _ = source.Should().NotContain(
            "global::Sample.ProductQuery request");

        _ = GetGeneratedMethods(driver).Should().ContainSingle();
    }

    [Fact]
    public void Generate_RequestNamespaceChanged_UpdatesFullyQualifiedType()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample.Products;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample.Catalog;

            public sealed record ProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "global::Sample.Catalog.ProductQuery request");

        _ = source.Should().NotContain(
            "global::Sample.Products.ProductQuery request");
    }

    [Fact]
    public void Generate_ResponseRequestChangedToVoidRequest_RemovesExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductCommand : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductCommand : IRequest;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        _ = driver.GetRunResult()
            .GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_UnrelatedTypeAdded_PreservesGeneratedSource()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string additionalSource = """
            namespace Sample;

            public sealed class Product
            {
                public int Id { get; set; }

                public string Name { get; set; } = "";
            }
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        var firstSource = GetGeneratedSource(driver);

        // Act
        CSharpCompilation updatedCompilation = AddSource(
            compilation,
            additionalSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var secondSource = GetGeneratedSource(driver);

        _ = secondSource.Should().Be(firstSource);
    }

    [Fact]
    public void Generate_RequestPropertyAdded_PreservesGeneratedSource()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery(int Id)
                : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery(
                int Id,
                string Name) : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        var firstSource = GetGeneratedSource(driver);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        _ = GetGeneratedSource(driver).Should().Be(firstSource);
    }

    [Fact]
    public void Generate_AssemblyNameChanged_UpdatesExtensionClassName()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper.CreateCompilation(
            source,
            "Products.Application");

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = compilation.WithAssemblyName(
            "Catalog.Application");

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var generatedSource = GetGeneratedSource(driver);

        _ = generatedSource.Should().Contain(
            "Generated_Catalog_002E_Application_MediatorExtensions");

        _ = generatedSource.Should().NotContain(
            "Generated_Products_002E_Application_MediatorExtensions");
    }

    [Fact]
    public void Generate_RequestDeclarationsReordered_PreservesGeneratedSource()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record UpdateProductCommand
                : IRequest<bool>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record UpdateProductCommand
                : IRequest<bool>;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        var firstSource = GetGeneratedSource(driver);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        _ = GetGeneratedSource(driver).Should().Be(firstSource);
    }

    [Fact]
    public void Generate_MultipleConsecutiveRuns_DoesNotDuplicateExtensions()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record UpdateProductCommand
                : IRequest<bool>;
            """;

        CSharpCompilation compilation = CompilationHelper.CreateCompilation(source);

        GeneratorDriver driver = CreateDriver(compilation);

        // Act
        for (var index = 0; index < 5; index++)
        {
            driver = RunGenerator(driver, compilation);
        }

        // Assert
        _ = driver.GetRunResult()
            .GeneratedTrees.Should().ContainSingle();

        _ = GetGeneratedMethods(driver).Should().HaveCount(2);
    }

    [Fact]
    public void Generate_UnchangedCompilation_ReusesCachedOutput()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        CSharpCompilation compilation = CompilationHelper.CreateCompilation(source);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        driver = RunGenerator(driver, compilation);

        // Assert
        (object Value, IncrementalStepRunReason Reason)[] outputSteps = driver.GetRunResult()
            .Results
            .Single()
            .TrackedOutputSteps
            .SelectMany(step => step.Value)
            .SelectMany(step => step.Outputs)
            .ToArray();

        _ = outputSteps.Should().NotBeEmpty();

        _ = outputSteps.Should().OnlyContain(
            output => output.Reason ==
                      IncrementalStepRunReason.Cached);
    }

    [Fact]
    public void Generate_ResponseTypeChanged_RecomputesGeneratedOutput()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<int>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery : IRequest<bool>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(driver, compilation);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        (object Value, IncrementalStepRunReason Reason)[] outputSteps = driver.GetRunResult()
            .Results
            .Single()
            .TrackedOutputSteps
            .SelectMany(step => step.Value)
            .SelectMany(step => step.Outputs)
            .ToArray();

        _ = outputSteps.Should().NotBeEmpty();

        _ = outputSteps.Should().Contain(
            output => output.Reason ==
                      IncrementalStepRunReason.Modified ||
                      output.Reason ==
                      IncrementalStepRunReason.New);

        _ = GetGeneratedSource(driver).Should()
            .Contain("Task<bool> SendAsync(");
    }

    [Fact]
    public void Generate_InvalidResponseCorrected_GeneratesExtension()
    {
        // Arrange
        const string initialSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductQuery
                : IRequest<MissingDto>;
            """;

        const string updatedSource = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductDto(int Id);

            public sealed record ProductQuery
                : IRequest<ProductDto>;
            """;

        CSharpCompilation compilation = CompilationHelper
            .CreateCompilation(initialSource);

        GeneratorDriver driver = CreateDriver(compilation);

        driver = RunGenerator(
            driver,
            compilation,
            assertCompilation: false);

        // Act
        CSharpCompilation updatedCompilation = ReplaceSource(
            compilation,
            updatedSource);

        driver = RunGenerator(driver, updatedCompilation);

        // Assert
        var source = GetGeneratedSource(driver);

        _ = source.Should().Contain(
            "Task<global::Sample.ProductDto> SendAsync(");

        _ = source.Should().Contain(
            "global::Sample.ProductQuery request");
    }

    private static GeneratorDriver CreateDriver(
        Compilation compilation)
    {
        var generator = new MediatorGenerator();

        return CSharpGeneratorDriver.Create(
            generators: new[]
            {
                generator.AsSourceGenerator()
            },
            parseOptions: (CSharpParseOptions)
                compilation.SyntaxTrees.First().Options,
            driverOptions: new GeneratorDriverOptions(
                IncrementalGeneratorOutputKind.None,
                trackIncrementalGeneratorSteps: true));
    }

    private static GeneratorDriver RunGenerator(
        GeneratorDriver driver,
        Compilation compilation,
        bool assertCompilation = true)
    {
        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out Compilation? outputCompilation,
            out ImmutableArray<Diagnostic> diagnostics,
            CancellationToken.None);

        _ = diagnostics.Should().BeEmpty();

        GeneratorDriverRunResult result = driver.GetRunResult();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Should().ContainSingle();

        _ = result.Results[0].Exception.Should().BeNull();

        if (assertCompilation)
        {
            Diagnostic[] errors = outputCompilation
                .GetDiagnostics(CancellationToken.None)
                .Where(diagnostic =>
                    diagnostic.Severity == DiagnosticSeverity.Error)
                .ToArray();

            _ = errors.Should().BeEmpty(
                string.Join(Environment.NewLine, errors));
        }

        return driver;
    }

    private static CSharpCompilation AddSource(
        CSharpCompilation compilation,
        string source)
    {
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            (CSharpParseOptions)
                compilation.SyntaxTrees.First().Options,
            cancellationToken: CancellationToken.None);

        return compilation.AddSyntaxTrees(syntaxTree);
    }

    private static CSharpCompilation ReplaceSource(
        CSharpCompilation compilation,
        string source)
    {
        SyntaxTree oldTree = compilation.SyntaxTrees.Single();

        SyntaxTree newTree = CSharpSyntaxTree.ParseText(
            source,
            (CSharpParseOptions)oldTree.Options,
            cancellationToken: CancellationToken.None);

        return compilation.ReplaceSyntaxTree(
            oldTree,
            newTree);
    }

    private static string GetGeneratedSource(
        GeneratorDriver driver)
    {
        return driver.GetRunResult()
            .GeneratedTrees
            .Single()
            .GetText(CancellationToken.None)
            .ToString();
    }

    private static MethodDeclarationSyntax[] GetGeneratedMethods(
        GeneratorDriver driver)
    {
        return driver.GetRunResult()
            .GeneratedTrees
            .SelectMany(tree => tree
                .GetRoot(CancellationToken.None)
                .DescendantNodes()
                .OfType<MethodDeclarationSyntax>())
            .Where(method =>
                method.Identifier.ValueText == "SendAsync")
            .ToArray();
    }
}
