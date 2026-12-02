using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class RequestDiscoveryTests
{
    [Fact]
    public void IsCandidate_WhenNodeIsClassDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.ClassDeclaration("Request");

        // Act
        bool result = RequestDiscovery.IsCandidate(node, CancellationToken.None);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsStructDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.StructDeclaration("Request");

        // Act
        bool result = RequestDiscovery.IsCandidate(node, CancellationToken.None);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsMethodDeclaration_ReturnsFalse()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.MethodDeclaration(
            SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)),
            "Execute");

        // Act
        bool result = RequestDiscovery.IsCandidate(node, CancellationToken.None);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestHasNoResponse_ReturnsRequestDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record DeleteProductCommand : IRequest;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Request.Should().NotBeNull();

        RequestDescriptor request = result.Request!;

        _ = request.RequestType.Should().Be("global::Application.DeleteProductCommand");
        _ = request.ResponseType.Should().BeNull();
        _ = request.HasResponse.Should().BeFalse();
        _ = request.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestHasResponse_ReturnsRequestDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record CreateProductCommand : IRequest<int>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Request.Should().NotBeNull();

        RequestDescriptor request = result.Request!;

        _ = request.RequestType.Should().Be("global::Application.CreateProductCommand");
        _ = request.ResponseType.Should().Be("int");
        _ = request.HasResponse.Should().BeTrue();
        _ = request.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestHasCustomResponse_ReturnsResponseType()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductResponse(int Id);

            public sealed record GetProductQuery : IRequest<ProductResponse>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.ResponseType.Should().Be("global::Application.ProductResponse");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestHasGenericResponse_ReturnsGenericResponseType()
    {
        // Arrange
        const string source = """
            using System.Collections.Generic;
            using Mediatron;

            namespace Application;

            public sealed record GetProductsQuery : IRequest<List<string>>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();

        _ = result.Request!.ResponseType.Should()
            .Be("global::System.Collections.Generic.List<string>");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenResponseIsNullable_PreservesNullableAnnotation()
    {
        // Arrange
        const string source = """
            #nullable enable

            using Mediatron;

            namespace Application;

            public sealed record GetProductQuery : IRequest<string?>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.ResponseType.Should().Be("string?");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenGenericResponseContainsNullableType_PreservesNullableAnnotation()
    {
        // Arrange
        const string source = """
            #nullable enable

            using System.Collections.Generic;
            using Mediatron;

            namespace Application;

            public sealed record GetProductsQuery : IRequest<List<string?>>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();

        _ = result.Request!.ResponseType.Should()
            .Be("global::System.Collections.Generic.List<string?>");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenResponseIsNullableValueType_PreservesNullableType()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record GetProductIdQuery : IRequest<int?>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.ResponseType.Should().Be("int?");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenResponseIsArray_ReturnsArrayType()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record GetProductsQuery : IRequest<string[]>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.ResponseType.Should().Be("string[]");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestAndResponseArePublicNestedTypes_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public static class GetProduct
            {
                public sealed record Query : IRequest<Response>;

                public sealed record Response(int Id);
            }
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Request.Should().NotBeNull();

        RequestDescriptor request = result.Request!;

        _ = request.RequestType.Should().Be("global::Application.GetProduct.Query");
        _ = request.ResponseType.Should().Be("global::Application.GetProduct.Response");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestIsRecordStruct_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public readonly record struct ProductQuery(int Id) : IRequest<int>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.RequestType.Should().Be("global::Application.ProductQuery");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestInheritsRequestInterface_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public interface IProductQuery : IRequest<int>;

            public sealed record ProductQuery : IProductQuery;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Request.Should().NotBeNull();
        _ = result.Request!.ResponseType.Should().Be("int");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestIsPartial_ReturnsSingleDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed partial class ProductQuery : IRequest<int>
            {
            }

            public sealed partial class ProductQuery
            {
                public int Id { get; init; }
            }
            """;

        // Act
        ImmutableArray<RequestDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().ContainSingle();
        _ = results[0].Request.Should().NotBeNull();
    }

    [Theory]
    [InlineData("public sealed class Product { }")]
    [InlineData("public abstract class ProductQuery : IRequest<int> { }")]
    [InlineData("public interface IProductQuery : IRequest<int> { }")]
    [InlineData("public enum ProductStatus { Active }")]
    public void DiscoverWithDiagnostics_WhenTypeIsNotSupportedRequest_ReturnsNoResult(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        ImmutableArray<RequestDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Theory]
    [InlineData("internal sealed record ProductQuery : IRequest<int>;")]
    [InlineData("internal sealed record ProductCommand : IRequest;")]
    [InlineData("file sealed record ProductQuery : IRequest<int>;")]
    public void DiscoverWithDiagnostics_WhenRequestIsNotPublic_ReportsMED001(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED001", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNestedRequestHasInternalContainer_ReportsMED001()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal static class GetProduct
            {
                public sealed record Query : IRequest<int>;
            }
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED001", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNestedRequestIsPrivate_ReportsMED001()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public static class GetProduct
            {
                private sealed record Query : IRequest<int>;
            }
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED001", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenResponseIsInternal_ReportsMED002()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed record ProductResponse;

            public sealed record ProductQuery : IRequest<ProductResponse>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED002", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenGenericResponseContainsInternalType_ReportsMED002()
    {
        // Arrange
        const string source = """
            using System.Collections.Generic;
            using Mediatron;

            namespace Application;

            internal sealed record ProductResponse;

            public sealed record ProductQuery : IRequest<List<ProductResponse>>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED002", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestImplementsMultipleResponseInterfaces_ReportsMED003()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>, IRequest<string>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED003", DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("public sealed record ProductQuery<T> : IRequest<T>;")]
    [InlineData("public sealed record ProductCommand<T> : IRequest;")]
    public void DiscoverWithDiagnostics_WhenRequestIsGeneric_ReportsMED004(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED004", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNestedRequestHasGenericContainer_ReportsMED004()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public class Container<T>
            {
                public sealed record Query : IRequest<int>;
            }
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED004", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestHasConflictingInterfaces_ReportsMED006()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest, IRequest<int>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED006", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenResponseContainsErrorType_ReturnsNoResult()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<MissingResponse>;
            """;

        // Act
        ImmutableArray<RequestDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenRequestIsValid_PreservesSourceLocation()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Location.IsInSource.Should().BeTrue();
        _ = result.Location.GetLineSpan().Path.Should().Be("Request.cs");

        string identifier = source.Substring(
            result.Location.SourceSpan.Start,
            result.Location.SourceSpan.Length);

        _ = identifier.Should().Be("ProductQuery");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenDiagnosticIsReported_PreservesIdentifierLocation()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed record ProductQuery : IRequest<int>;
            """;

        // Act
        RequestDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().NotBeNull();

        Location location = result.Diagnostic!.Location;

        _ = location.IsInSource.Should().BeTrue();

        string identifier = source.Substring(
            location.SourceSpan.Start,
            location.SourceSpan.Length);

        _ = identifier.Should().Be("ProductQuery");
    }

    private static void AssertDiagnostic(
        RequestDiscoveryResult result,
        string diagnosticId,
        DiagnosticSeverity severity)
    {
        _ = result.Request.Should().BeNull();
        _ = result.Diagnostic.Should().NotBeNull();
        _ = result.Diagnostic!.Id.Should().Be(diagnosticId);
        _ = result.Diagnostic.Severity.Should().Be(severity);
    }

    private static RequestDiscoveryResult DiscoverSingle(string source) => Discover(source).Single();

    private static ImmutableArray<RequestDiscoveryResult> Discover(string source)
    {
        CSharpCompilation compilation = DiscoveryCompilationFactory.Create(source, "Request.cs");

        RequestDiscoveryTestGenerator generator = new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(compilation);

        GeneratorDriverRunResult runResult = driver.GetRunResult();

        _ = runResult.Results.Should().ContainSingle();
        _ = runResult.Results[0].Exception.Should().BeNull();

        return generator.Results.ToImmutableArray();
    }

    private sealed class RequestDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<RequestDiscoveryResult> Results { get; } = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<RequestDiscoveryResult?> results = context.SyntaxProvider
                .CreateSyntaxProvider(
                    RequestDiscovery.IsCandidate,
                    RequestDiscovery.DiscoverWithDiagnostics);

            context.RegisterSourceOutput(
                results,
                (_, result) =>
                {
                    if (result is not null)
                    {
                        Results.Add(result);
                    }
                });
        }
    }
}