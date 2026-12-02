
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class HandlerDiscoveryTests
{
    [Fact]
    public void IsCandidate_WhenNodeIsClassDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.ClassDeclaration("Handler");

        // Act
        bool result = HandlerDiscovery.IsCandidate(node, CancellationToken.None);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsMethodDeclaration_ReturnsFalse()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.MethodDeclaration(
            SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)),
            "Handle");

        // Act
        bool result = HandlerDiscovery.IsCandidate(node, CancellationToken.None);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Discover_WhenHandlerHandlesVoidRequest_ReturnsHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCommand : IRequest;

            public sealed class ProductHandler : IRequestHandler<ProductCommand>
            {
                public Task Handle(ProductCommand request, CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.IRequestHandler<global::Application.ProductCommand>");

        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");

        _ = handler.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Discover_WhenHandlerHandlesResponseRequest_ReturnsHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public sealed class ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.IRequestHandler<global::Application.ProductQuery, int>");

        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");

        _ = handler.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Discover_WhenHandlerIsInternal_ReturnsHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            internal sealed class ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");
    }

    [Theory]
    [InlineData("public")]
    [InlineData("internal")]
    public void Discover_WhenNestedHandlerIsAccessible_ReturnsHandlerDescriptor(
        string accessibility)
    {
        // Arrange
        string source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public static class GetProduct
            {
                public sealed record Query : IRequest<Response>;

                public sealed record Response(int Id);

                {{accessibility}} sealed class Handler : IRequestHandler<Query, Response>
                {
                    public Task<Response> Handle(Query request, CancellationToken cancellationToken)
                    {
                        return Task.FromResult(new Response(1));
                    }
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.GetProduct.Handler");

        _ = handler.ServiceType.Should().Be(
            "global::Mediatron.IRequestHandler<" +
            "global::Application.GetProduct.Query, " +
            "global::Application.GetProduct.Response>");
    }

    [Fact]
    public void Discover_WhenNestedHandlerHasInternalContainer_ReturnsHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            internal static class ProductFeature
            {
                public sealed class Handler : IRequestHandler<ProductQuery, int>
                {
                    public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                    {
                        return Task.FromResult(1);
                    }
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductFeature.Handler");
    }

    [Theory]
    [InlineData("private")]
    [InlineData("protected")]
    [InlineData("private protected")]
    public void Discover_WhenNestedHandlerIsNotAccessible_ReturnsNoDescriptor(
        string accessibility)
    {
        // Arrange
        string source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public class ProductFeature
            {
                {{accessibility}} sealed class Handler : IRequestHandler<ProductQuery, int>
                {
                    public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                    {
                        return Task.FromResult(1);
                    }
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerIsFileLocal_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            file sealed class ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerIsAbstract_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public abstract class ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public abstract Task<int> Handle(
                    ProductQuery request,
                    CancellationToken cancellationToken);
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerIsOpenGeneric_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public sealed class ProductHandler<T> : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerHasGenericContainer_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public class Container<T>
            {
                public sealed class Handler : IRequestHandler<ProductQuery, int>
                {
                    public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                    {
                        return Task.FromResult(1);
                    }
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerIsStruct_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public readonly struct ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerIsPartial_ReturnsSingleDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            internal sealed partial class ProductHandler : IRequestHandler<ProductQuery, int>
            {
            }

            internal sealed partial class ProductHandler
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().ContainSingle();

        _ = handlers[0].ImplementationType.Should()
            .Be("global::Application.ProductHandler");
    }

    [Fact]
    public void Discover_WhenHandlerImplementsMultipleHandlerInterfaces_ReturnsDescriptorForEachInterface()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record CreateProductCommand : IRequest<int>;

            public sealed record DeleteProductCommand : IRequest;

            internal sealed class ProductHandler :
                IRequestHandler<CreateProductCommand, int>,
                IRequestHandler<DeleteProductCommand>
            {
                public Task<int> Handle(
                    CreateProductCommand request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }

                public Task Handle(
                    DeleteProductCommand request,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().HaveCount(2);

        _ = handlers.Should().OnlyContain(
            handler => handler.ImplementationType == "global::Application.ProductHandler");

        _ = handlers.Select(handler => handler.ServiceType).Should().BeEquivalentTo(
            "global::Mediatron.IRequestHandler<global::Application.CreateProductCommand, int>",
            "global::Mediatron.IRequestHandler<global::Application.DeleteProductCommand>");
    }

    [Fact]
    public void Discover_WhenHandlerInheritsHandlerInterface_ReturnsHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public interface IProductHandler : IRequestHandler<ProductQuery, int>
            {
            }

            internal sealed class ProductHandler : IProductHandler
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.IRequestHandler<global::Application.ProductQuery, int>");
    }

    [Fact]
    public void Discover_WhenHandlerInheritsAbstractHandler_ReturnsConcreteHandlerDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public abstract class BaseHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }

            internal sealed class ProductHandler : BaseHandler
            {
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");
    }

    [Fact]
    public void Discover_WhenHandlerHasGenericNullableResponse_PreservesNullableAnnotation()
    {
        // Arrange
        const string source = """
            #nullable enable

            using System.Collections.Generic;
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<List<string?>>;

            internal sealed class ProductHandler : IRequestHandler<ProductQuery, List<string?>>
            {
                public Task<List<string?>> Handle(
                    ProductQuery request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(new List<string?>());
                }
            }
            """;

        // Act
        HandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should().Be(
            "global::Mediatron.IRequestHandler<" +
            "global::Application.ProductQuery, " +
            "global::System.Collections.Generic.List<string?>>");
    }

    [Fact]
    public void Discover_WhenHandlerInterfaceContainsErrorType_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed class ProductHandler : IRequestHandler<MissingRequest, int>
            {
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenClassDoesNotImplementHandlerInterface_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            namespace Application;

            public sealed class ProductService
            {
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenTypeImplementsNotificationHandler_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            internal sealed class ProductHandler : INotificationHandler<ProductCreatedEvent>
            {
                public Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        ImmutableArray<HandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenRequestAndHandlerAreDiscovered_ReturnsMatchingServiceIdentity()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            internal sealed class ProductHandler : IRequestHandler<ProductQuery, int>
            {
                public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        HandlerDiscoveryTestGenerator generator = RunGenerator(source);

        // Assert
        _ = generator.Handlers.Should().ContainSingle();
        _ = generator.Requests.Should().ContainSingle();

        _ = generator.Handlers[0].ServiceIdentity.Should()
            .Be(generator.Requests[0].ServiceIdentity);
    }

    private static HandlerDescriptor DiscoverSingle(string source) => Discover(source).Single();

    private static ImmutableArray<HandlerDescriptor> Discover(string source)
    {
        HandlerDiscoveryTestGenerator generator = RunGenerator(source);

        return generator.Handlers.ToImmutableArray();
    }

    private static HandlerDiscoveryTestGenerator RunGenerator(string source)
    {
        CSharpCompilation compilation = DiscoveryCompilationFactory.Create(source, "Handler.cs");

        HandlerDiscoveryTestGenerator generator = new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(compilation);

        GeneratorDriverRunResult runResult = driver.GetRunResult();

        _ = runResult.Results.Should().ContainSingle();
        _ = runResult.Results[0].Exception.Should().BeNull();

        return generator;
    }

    private sealed class HandlerDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<HandlerDescriptor> Handlers { get; } = [];

        public List<RequestDescriptor> Requests { get; } = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<ImmutableArray<HandlerDescriptor>> handlers =
                context.SyntaxProvider.CreateSyntaxProvider(
                    HandlerDiscovery.IsCandidate,
                    HandlerDiscovery.Discover);

            IncrementalValuesProvider<RequestDescriptor?> requests =
                context.SyntaxProvider.CreateSyntaxProvider(
                    RequestDiscovery.IsCandidate,
                    RequestDiscovery.Discover);

            context.RegisterSourceOutput(
                handlers,
                (_, descriptors) => Handlers.AddRange(descriptors));

            context.RegisterSourceOutput(
                requests,
                (_, request) =>
                {
                    if (request is not null)
                    {
                        Requests.Add(request);
                    }
                });
        }
    }
}
