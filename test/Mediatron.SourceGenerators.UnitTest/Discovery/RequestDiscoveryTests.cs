using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class RequestDiscoveryTests
{
    [Theory]
    [InlineData("public class")]
    [InlineData("public sealed class")]
    [InlineData("public record")]
    [InlineData("public sealed record")]
    [InlineData("public struct")]
    [InlineData("public readonly struct")]
    [InlineData("public record struct")]
    [InlineData("public readonly record struct")]
    public void Discover_PublicRequestWithResponse_ReturnsRequestModel(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Sample;

            {{declaration}} CreateProductCommand : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().ContainSingle();

        _ = requests[0].RequestType.Should()
            .Be("global::Sample.CreateProductCommand");

        _ = requests[0].ResponseType.Should().Be("int");
    }

    [Theory]
    [InlineData("internal class")]
    [InlineData("internal sealed class")]
    [InlineData("internal record")]
    [InlineData("internal struct")]
    [InlineData("class")]
    [InlineData("record")]
    public void Discover_NonPublicRequest_ReturnsNoRequestModel(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Sample;

            {{declaration}} CreateProductCommand : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_AbstractRequest_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public abstract class ProductCommand : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_OpenGenericRequest_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public class ProductQuery<T> : IRequest<T>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_NestedRequest_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public class Container
            {
                public sealed class ProductQuery : IRequest<int>
                {
                }
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_FileLocalRequest_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            file sealed class ProductQuery : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_RequestInterface_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public interface IProductQuery : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_VoidRequest_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record DeleteProductCommand : IRequest;
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_Notification_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record ProductCreatedEvent : INotification;
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_UnrelatedType_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            namespace Sample;

            public sealed class Product
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_DifferentRequestInterface_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            namespace Sample;

            public interface IRequest<TResponse>
            {
            }

            public sealed class ProductQuery : IRequest<int>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_MultipleResponseInterfaces_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed class ProductQuery
                : IRequest<int>, IRequest<string>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_InheritedRequestInterface_ReturnsRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public abstract class BaseQuery : IRequest<int>
            {
            }

            public sealed class ProductQuery : BaseQuery
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().ContainSingle();

        _ = requests[0].RequestType.Should()
            .Be("global::Sample.ProductQuery");

        _ = requests[0].ResponseType.Should().Be("int");
    }

    [Fact]
    public void Discover_CustomRequestInterface_ReturnsRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public interface IProductQuery : IRequest<int>
            {
            }

            public sealed class ProductQuery : IProductQuery
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().ContainSingle();

        _ = requests[0].RequestType.Should()
            .Be("global::Sample.ProductQuery");

        _ = requests[0].ResponseType.Should().Be("int");
    }

    [Theory]
    [InlineData("int", "int")]
    [InlineData("int?", "int?")]
    [InlineData("bool", "bool")]
    [InlineData("string", "string")]
    [InlineData("string?", "string?")]
    [InlineData("Guid", "global::System.Guid")]
    [InlineData("ProductDto", "global::Sample.ProductDto")]
    [InlineData("ProductDto?", "global::Sample.ProductDto?")]
    [InlineData("ProductDto[]", "global::Sample.ProductDto[]")]
    [InlineData("ProductDto?[]", "global::Sample.ProductDto?[]")]
    [InlineData("ProductDto[]?", "global::Sample.ProductDto[]?")]
    [InlineData(
        "List<ProductDto>",
        "global::System.Collections.Generic.List<global::Sample.ProductDto>")]
    [InlineData(
        "List<ProductDto?>",
        "global::System.Collections.Generic.List<global::Sample.ProductDto?>")]
    [InlineData(
        "IEnumerable<ProductDto>",
        "global::System.Collections.Generic.IEnumerable<global::Sample.ProductDto>")]
    [InlineData(
        "Dictionary<int, ProductDto>",
        "global::System.Collections.Generic.Dictionary<int, global::Sample.ProductDto>")]
    [InlineData(
        "Result<ProductDto>",
        "global::Sample.Result<global::Sample.ProductDto>")]
    public void Discover_PublicResponseType_PreservesResponseType(
        string responseType,
        string expectedResponseType)
    {
        // Arrange
        string source = $$"""
            using System;
            using System.Collections.Generic;
            using Mediatron;

            namespace Sample;

            public sealed class ProductDto
            {
            }

            public sealed class Result<T>
            {
            }

            public sealed class ProductQuery
                : IRequest<{{responseType}}>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().ContainSingle();

        _ = requests[0].ResponseType.Should()
            .Be(expectedResponseType);
    }

    [Theory]
    [InlineData("InternalDto")]
    [InlineData("InternalDto[]")]
    [InlineData("List<InternalDto>")]
    [InlineData("Dictionary<int, InternalDto>")]
    [InlineData("Result<List<InternalDto>>")]
    public void Discover_NonPublicResponseType_ReturnsNoRequestModel(
        string responseType)
    {
        // Arrange
        string source = $$"""
            using System.Collections.Generic;
            using Mediatron;

            namespace Sample;

            internal sealed class InternalDto
            {
            }

            public sealed class Result<T>
            {
            }

            public sealed class ProductQuery
                : IRequest<{{responseType}}>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_PublicNestedResponse_ReturnsRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public class Container
            {
                public sealed class ProductDto
                {
                }
            }

            public sealed class ProductQuery
                : IRequest<Container.ProductDto>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().ContainSingle();

        _ = requests[0].ResponseType.Should()
            .Be("global::Sample.Container.ProductDto");
    }

    [Fact]
    public void Discover_PublicResponseInsideInternalType_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            internal class Container
            {
                public sealed class ProductDto
                {
                }
            }

            public sealed class ProductQuery
                : IRequest<Container.ProductDto>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_UnresolvedResponseType_ReturnsNoRequestModel()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed class ProductQuery
                : IRequest<MissingDto>
            {
            }
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().BeEmpty();
    }

    [Fact]
    public void Discover_MultipleValidRequests_ReturnsAllRequestModels()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Sample;

            public sealed record CreateProductCommand : IRequest<int>;

            public sealed record UpdateProductCommand : IRequest<bool>;

            public sealed record GetProductQuery : IRequest<string>;

            public sealed record DeleteProductCommand : IRequest;
            """;

        // Act
        var requests = DiscoverRequests(source);

        // Assert
        _ = requests.Should().HaveCount(3);

        _ = requests.Should().Contain(
            new RequestModel(
                "global::Sample.CreateProductCommand",
                "int"));

        _ = requests.Should().Contain(
            new RequestModel(
                "global::Sample.UpdateProductCommand",
                "bool"));

        _ = requests.Should().Contain(
            new RequestModel(
                "global::Sample.GetProductQuery",
                "string"));
    }

    private static RequestModel[] DiscoverRequests(string source)
    {
        // Arrange
        var compilation =
            CompilationHelper.CreateCompilation(source);

        var generator = new DiscoveryTestGenerator();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: new[] { generator.AsSourceGenerator() },
            parseOptions: (CSharpParseOptions)
                compilation.SyntaxTrees.Single().Options);

        // Act
        driver = driver.RunGenerators(compilation);

        // Assert
        _ = driver.GetRunResult().Diagnostics.Should().BeEmpty();

        return generator.Requests.ToArray();
    }

    private sealed class DiscoveryTestGenerator
        : IIncrementalGenerator
    {
        public List<RequestModel> Requests { get; } = [];

        public void Initialize(
            IncrementalGeneratorInitializationContext context)
        {
            var requests = context.SyntaxProvider
                .CreateSyntaxProvider(
                    predicate: RequestDiscovery.IsCandidate,
                    transform: RequestDiscovery.Discover)
                .Where(static request => request is not null)
                .Select(static (request, _) => request!)
                .Collect();

            context.RegisterSourceOutput(
                requests,
                (_, models) => Requests.AddRange(models));
        }
    }
}
