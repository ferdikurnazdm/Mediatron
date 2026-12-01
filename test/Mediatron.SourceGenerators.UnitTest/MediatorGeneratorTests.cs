using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class MediatorGeneratorTests
{
    [Fact]
    public void Generate_ValidRequest_ProducesExtensionSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().ContainSingle();

        string generatedSource = GetGeneratedSource(result);

        _ = generatedSource.Should().Contain(
            "global::Sample.CreateProductCommand request");

        _ = generatedSource.Should().Contain(
            "Task<int> SendAsync(");
    }

    [Fact]
    public void Generate_ValidRequest_ProducesExpectedHintName()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductQuery : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        GeneratedSourceResult[] generatedSources = result.Results
            .SelectMany(item => item.GeneratedSources)
            .ToArray();

        _ = generatedSources.Should().ContainSingle();

        _ = generatedSources[0].HintName.Should()
            .Be("MediatorExtensions.g.cs");
    }

    [Fact]
    public void Generate_NoRequests_ProducesNoSource()
    {
        // Arrange
        const string source = """
            namespace Sample;

            public sealed class Product
            {
            }
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_EmptyCompilation_ProducesNoSource()
    {
        // Arrange
        const string source = "";

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_VoidRequest_ProducesNoSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record DeleteProductCommand
                : IRequest;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_Notification_ProducesNoSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductCreatedEvent
                : INotification;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_InternalRequest_ProducesNoSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            internal sealed record ProductQuery
                : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    [Fact]
    public void Generate_MultipleRequests_ProducesAllExtensions()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record UpdateProductCommand
                : IRequest<bool>;

            public sealed record GetProductQuery
                : IRequest<string>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().ContainSingle();

        MethodDeclarationSyntax[] methods = GetGeneratedMethods(result);

        _ = methods.Should().HaveCount(3);

        string generatedSource = GetGeneratedSource(result);

        _ = generatedSource.Should().Contain(
            "global::Sample.CreateProductCommand request");

        _ = generatedSource.Should().Contain(
            "global::Sample.UpdateProductCommand request");

        _ = generatedSource.Should().Contain(
            "global::Sample.GetProductQuery request");
    }

    [Fact]
    public void Generate_MixedRequestTypes_ProducesOnlyResponseExtensions()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record DeleteProductCommand
                : IRequest;

            public sealed record ProductCreatedEvent
                : INotification;

            internal sealed record InternalQuery
                : IRequest<string>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        MethodDeclarationSyntax[] methods = GetGeneratedMethods(result);

        _ = methods.Should().ContainSingle();

        string generatedSource = GetGeneratedSource(result);

        _ = generatedSource.Should().Contain(
            "CreateProductCommand request");

        _ = generatedSource.Should().NotContain(
            "DeleteProductCommand request");

        _ = generatedSource.Should().NotContain(
            "ProductCreatedEvent request");

        _ = generatedSource.Should().NotContain(
            "InternalQuery request");
    }

    [Fact]
    public void Generate_PartialRequest_ProducesSingleExtension()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed partial class ProductQuery
                : IRequest<int>
            {
            }

            public sealed partial class ProductQuery
            {
            }
            """;

        // Act
        (GeneratorDriverRunResult? result, Compilation? compilation) = RunGenerator(source);

        // Assert
        _ = GetGeneratedMethods(result).Should().ContainSingle();

        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_RequestsWithSameNameInDifferentNamespaces_ProducesDistinctExtensions()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Products
            {
                public sealed record GetQuery : IRequest<int>;
            }

            namespace Customers
            {
                public sealed record GetQuery : IRequest<string>;
            }
            """;

        // Act
        (GeneratorDriverRunResult? result, Compilation? compilation) = RunGenerator(source);

        // Assert
        _ = GetGeneratedMethods(result).Should().HaveCount(2);

        string generatedSource = GetGeneratedSource(result);

        _ = generatedSource.Should().Contain(
            "global::Products.GetQuery request");

        _ = generatedSource.Should().Contain(
            "global::Customers.GetQuery request");

        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_ValidRequest_ProducesPublicExtensionClass()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductQuery : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(
            source,
            "Sample.Application");

        // Assert
        string generatedSource = GetGeneratedSource(result);

        _ = generatedSource.Should().Contain(
            "public static class Generated_Sample_002E_Application_MediatorExtensions");

        _ = generatedSource.Should().Contain(
            "public static global::System.Threading.Tasks.Task<int> SendAsync(");
    }

    [Theory]
    [InlineData(
        "Products.Application",
        "Generated_Products_002E_Application_MediatorExtensions")]
    [InlineData(
        "Orders.Application",
        "Generated_Orders_002E_Application_MediatorExtensions")]
    [InlineData(
        "Customers-Application",
        "Generated_Customers_002D_Application_MediatorExtensions")]
    public void Generate_DifferentAssemblyNames_ProducesExpectedClassName(
        string assemblyName,
        string expectedClassName)
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductQuery : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source, assemblyName);

        // Assert
        _ = GetGeneratedSource(result).Should()
            .Contain($"public static class {expectedClassName}");
    }

    [Fact]
    public void Generate_ValidRequest_ProducesCompilableSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult _, Compilation? compilation) = RunGenerator(source);

        // Assert
        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_ResponseRequestWithoutGenericArguments_CompilesSuccessfully()
    {
        // Arrange
        const string source = """
            using System.Threading.Tasks;
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed class ProductService
            {
                public async Task<int> CreateAsync(
                    IMediator mediator)
                {
                    var command = new CreateProductCommand();

                    return await mediator.SendAsync(command);
                }
            }
            """;

        // Act
        (GeneratorDriverRunResult _, Compilation? compilation) = RunGenerator(source);

        // Assert
        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_ResponseRequestWithCancellationToken_CompilesSuccessfully()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed class ProductService
            {
                public async Task<int> CreateAsync(
                    IMediator mediator,
                    CancellationToken cancellationToken)
                {
                    var command = new CreateProductCommand();

                    return await mediator.SendAsync(
                        command,
                        cancellationToken);
                }
            }
            """;

        // Act
        (GeneratorDriverRunResult _, Compilation? compilation) = RunGenerator(source);

        // Assert
        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_ResponseRequest_ResolvesExpectedResponseType()
    {
        // Arrange
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        const string source = """
        using System.Threading.Tasks;
        using Mediatron;

        namespace Sample;

        public sealed record CreateProductCommand
            : IRequest<int>;

        public sealed class ProductService
        {
            public async Task ExecuteAsync(
                IMediator mediator)
            {
                var command = new CreateProductCommand();

                var result = await mediator.SendAsync(command);
            }
        }
        """;

        // Act
        (_, Compilation? compilation) = RunGenerator(source);

        // Assert
        AssertCompilationHasNoErrors(compilation);

        SyntaxTree syntaxTree = compilation.SyntaxTrees.First();

        SyntaxNode root = syntaxTree.GetRoot(cancellationToken);

        InvocationExpressionSyntax invocation = root
            .DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Single();

        SemanticModel semanticModel = compilation.GetSemanticModel(syntaxTree);

        var method = semanticModel
            .GetSymbolInfo(invocation, cancellationToken)
            .Symbol as IMethodSymbol;

        _ = method.Should().NotBeNull();

        _ = method!.ReducedFrom.Should().NotBeNull();

        _ = method.ReturnType.ToDisplayString().Should()
            .Be("System.Threading.Tasks.Task<int>");

        AwaitExpressionSyntax awaitExpression = root
            .DescendantNodes()
            .OfType<AwaitExpressionSyntax>()
            .Single();

        ITypeSymbol? responseType = semanticModel
            .GetTypeInfo(awaitExpression, cancellationToken)
            .Type;

        _ = responseType.Should().NotBeNull();

        _ = responseType!.SpecialType.Should()
            .Be(SpecialType.System_Int32);
    }

    [Fact]
    public void Generate_GeneratedExtensionAndCoreApi_CoexistSuccessfully()
    {
        // Arrange
        const string source = """
            using System.Threading.Tasks;
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record DeleteProductCommand
                : IRequest;

            public sealed record ProductCreatedEvent
                : INotification;

            public sealed class ProductService
            {
                public async Task ExecuteAsync(
                    IMediator mediator)
                {
                    var create = new CreateProductCommand();

                    int first = await mediator.SendAsync<
                        CreateProductCommand, int>(create);

                    int second = await mediator.SendAsync(create);

                    await mediator.SendAsync(
                        new DeleteProductCommand());

                    await mediator.PublishAsync(
                        new ProductCreatedEvent());
                }
            }
            """;

        // Act
        (GeneratorDriverRunResult _, Compilation? compilation) = RunGenerator(source);

        // Assert
        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_NullableResponse_PreservesNullableAnnotation()
    {
        // Arrange
        const string source = """
            #nullable enable

            using Mediatron;

            namespace Sample;

            public sealed record GetProductQuery
                : IRequest<string?>;
            """;

        // Act
        (GeneratorDriverRunResult? result, Compilation? compilation) = RunGenerator(source);

        // Assert
        _ = GetGeneratedSource(result).Should()
            .Contain("Task<string?> SendAsync(");

        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_ComplexGenericResponse_ProducesCompilableSource()
    {
        // Arrange
        const string source = """
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Sample;

            public sealed record ProductDto(int Id);

            public sealed record Result<T>(T Value);

            public sealed record GetProductsQuery
                : IRequest<Result<List<ProductDto>>>;

            public sealed class ProductService
            {
                public Task<Result<List<ProductDto>>> GetAsync(
                    IMediator mediator)
                {
                    return mediator.SendAsync(
                        new GetProductsQuery());
                }
            }
            """;

        // Act
        (GeneratorDriverRunResult? result, Compilation? compilation) = RunGenerator(source);

        // Assert
        _ = GetGeneratedSource(result).Should().Contain(
            "global::Sample.Result<global::System.Collections.Generic.List<global::Sample.ProductDto>>");

        AssertCompilationHasNoErrors(compilation);
    }

    [Fact]
    public void Generate_SameCompilation_ProducesDeterministicSource()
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

        // Act
        (GeneratorDriverRunResult? firstResult, _) = RunGenerator(source);
        (GeneratorDriverRunResult? secondResult, _) = RunGenerator(source);

        // Assert
        _ = GetGeneratedSource(firstResult).Should()
            .Be(GetGeneratedSource(secondResult));
    }

    [Fact]
    public void Generate_RequestsInDifferentOrder_ProducesIdenticalSource()
    {
        // Arrange
        const string firstSource = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand
                : IRequest<int>;

            public sealed record UpdateProductCommand
                : IRequest<bool>;
            """;

        const string secondSource = """
            using Mediatron;

            namespace Sample;

            public sealed record UpdateProductCommand
                : IRequest<bool>;

            public sealed record CreateProductCommand
                : IRequest<int>;
            """;

        // Act
        (GeneratorDriverRunResult? firstResult, _) = RunGenerator(firstSource);
        (GeneratorDriverRunResult? secondResult, _) = RunGenerator(secondSource);

        // Assert
        _ = GetGeneratedSource(firstResult).Should()
            .Be(GetGeneratedSource(secondResult));
    }

    [Fact]
    public void Generate_RequestWithUnresolvedResponse_ProducesNoSource()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductQuery
                : IRequest<MissingDto>;
            """;

        // Act
        (GeneratorDriverRunResult? result, _) = RunGenerator(source);

        // Assert
        _ = result.GeneratedTrees.Should().BeEmpty();
    }

    private static (
        GeneratorDriverRunResult Result,
        Compilation Compilation)
        RunGenerator(
            string source,
            string assemblyName = "Mediatron.TestAssembly")
    {
        CSharpCompilation compilation = CompilationHelper.CreateCompilation(
            source,
            assemblyName);

        var generator = new MediatorGenerator();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: new[]
            {
                generator.AsSourceGenerator()
            },
            parseOptions: (CSharpParseOptions)
                compilation.SyntaxTrees.Single().Options);

        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out Compilation? outputCompilation,
            out ImmutableArray<Diagnostic> diagnostics);

        _ = diagnostics.Should().BeEmpty();

        GeneratorDriverRunResult result = driver.GetRunResult();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Should().ContainSingle();

        _ = result.Results[0].Exception.Should().BeNull();

        return (result, outputCompilation);
    }

    private static string GetGeneratedSource(
        GeneratorDriverRunResult result)
    {
        return result.GeneratedTrees
            .Single()
            .GetText()
            .ToString();
    }

    private static MethodDeclarationSyntax[] GetGeneratedMethods(
        GeneratorDriverRunResult result)
    {
        return result.GeneratedTrees
            .SelectMany(tree => tree.GetRoot()
                .DescendantNodes()
                .OfType<MethodDeclarationSyntax>())
            .Where(method =>
                method.Identifier.ValueText == "SendAsync")
            .ToArray();
    }

    private static void AssertCompilationHasNoErrors(
        Compilation compilation)
    {
        Diagnostic[] errors = compilation.GetDiagnostics()
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error)
            .ToArray();

        _ = errors.Should().BeEmpty(
            string.Join(
                Environment.NewLine,
                errors.Select(error => error.ToString())));
    }
}
