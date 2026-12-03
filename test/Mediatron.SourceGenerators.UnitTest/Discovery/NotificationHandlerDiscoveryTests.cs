
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class NotificationHandlerDiscoveryTests
{
    private static readonly string[] _expectedServiceTypes = new[]
    {
        "global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>",
        "global::Mediatron.INotificationHandler<global::Application.ProductDeletedEvent>"
    };

    private static readonly string[] _expectedImplementationType = new[]
    {
        "global::Application.FirstHandler",
        "global::Application.SecondHandler"
    };

    [Fact]
    public void IsCandidate_WhenNodeIsClassDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.ClassDeclaration("Handler");

        // Act
        bool result = NotificationHandlerDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsStructDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.StructDeclaration("Handler");

        // Act
        bool result = NotificationHandlerDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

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
        bool result = NotificationHandlerDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Theory]
    [InlineData("public")]
    [InlineData("internal")]
    public void Discover_WhenHandlerIsAccessible_ReturnsDescriptor(
        string accessibility)
    {
        // Arrange
        string source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            {{accessibility}} sealed class ProductHandler : INotificationHandler<ProductCreatedEvent>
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
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>");

        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");

        _ = handler.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData("public")]
    [InlineData("internal")]
    [InlineData("protected internal")]
    public void Discover_WhenNestedHandlerIsAccessible_ReturnsDescriptor(
        string accessibility)
    {
        // Arrange
        string source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public class ProductEvents
            {
                public sealed record Created : INotification;

                {{accessibility}} sealed class Handler : INotificationHandler<Created>
                {
                    public Task Handle(
                        Created notification,
                        CancellationToken cancellationToken)
                    {
                        return Task.CompletedTask;
                    }
                }
            }
            """;

        // Act
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductEvents.Handler");

        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.INotificationHandler<global::Application.ProductEvents.Created>");
    }

    [Fact]
    public void Discover_WhenNestedHandlerHasInternalContainer_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            internal static class ProductHandlers
            {
                public sealed class Handler : INotificationHandler<ProductCreatedEvent>
                {
                    public Task Handle(
                        ProductCreatedEvent notification,
                        CancellationToken cancellationToken)
                    {
                        return Task.CompletedTask;
                    }
                }
            }
            """;

        // Act
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandlers.Handler");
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

            public sealed record ProductCreatedEvent : INotification;

            public class ProductHandlers
            {
                {{accessibility}} sealed class Handler : INotificationHandler<ProductCreatedEvent>
                {
                    public Task Handle(
                        ProductCreatedEvent notification,
                        CancellationToken cancellationToken)
                    {
                        return Task.CompletedTask;
                    }
                }
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            file sealed class ProductHandler : INotificationHandler<ProductCreatedEvent>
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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            public abstract class ProductHandler : INotificationHandler<ProductCreatedEvent>
            {
                public abstract Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken);
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            public sealed class ProductHandler<T> : INotificationHandler<ProductCreatedEvent>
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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            public class Container<T>
            {
                public sealed class Handler : INotificationHandler<ProductCreatedEvent>
                {
                    public Task Handle(
                        ProductCreatedEvent notification,
                        CancellationToken cancellationToken)
                    {
                        return Task.CompletedTask;
                    }
                }
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            public readonly struct ProductHandler : INotificationHandler<ProductCreatedEvent>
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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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

            public sealed record ProductCreatedEvent : INotification;

            internal sealed partial class ProductHandler : INotificationHandler<ProductCreatedEvent>
            {
            }

            internal sealed partial class ProductHandler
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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().ContainSingle();

        _ = handlers[0].ImplementationType.Should()
            .Be("global::Application.ProductHandler");
    }

    [Fact]
    public void Discover_WhenHandlerImplementsMultipleNotificationInterfaces_ReturnsDescriptorForEach()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            public sealed record ProductDeletedEvent : INotification;

            internal sealed class ProductHandler :
                INotificationHandler<ProductCreatedEvent>,
                INotificationHandler<ProductDeletedEvent>
            {
                public Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }

                public Task Handle(
                    ProductDeletedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().HaveCount(2);

        _ = handlers.Should().OnlyContain(
            handler => handler.ImplementationType == "global::Application.ProductHandler");

        _ = handlers.Select(handler => handler.ServiceType)
            .Should().BeEquivalentTo(_expectedServiceTypes);

        _ = handlers.Select(handler => handler.ServiceIdentity)
            .Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Discover_WhenMultipleHandlersImplementSameNotificationInterface_ReturnsAllDescriptors()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            internal sealed class FirstHandler : INotificationHandler<ProductCreatedEvent>
            {
                public Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }

            internal sealed class SecondHandler : INotificationHandler<ProductCreatedEvent>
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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().HaveCount(2);

        _ = handlers.Select(handler => handler.ImplementationType)
            .Should().BeEquivalentTo(_expectedImplementationType);

        _ = handlers.Select(handler => handler.ServiceIdentity)
            .Distinct()
            .Should().ContainSingle();
    }

    [Fact]
    public void Discover_WhenHandlerInheritsNotificationHandlerInterface_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            public interface IProductHandler : INotificationHandler<ProductCreatedEvent>
            {
            }

            internal sealed class ProductHandler : IProductHandler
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
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>");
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

            public sealed record ProductCreatedEvent : INotification;

            public abstract class BaseHandler : INotificationHandler<ProductCreatedEvent>
            {
                public Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }

            internal sealed class ProductHandler : BaseHandler
            {
            }
            """;

        // Act
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ImplementationType.Should()
            .Be("global::Application.ProductHandler");
    }

    [Fact]
    public void Discover_WhenHandlerInterfaceContainsErrorType_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed class ProductHandler : INotificationHandler<MissingNotification>
            {
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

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
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenTypeImplementsVoidRequestHandler_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductCommand : IRequest;

            internal sealed class ProductHandler : IRequestHandler<ProductCommand>
            {
                public Task Handle(
                    ProductCommand request,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenTypeImplementsResponseRequestHandler_ReturnsNoDescriptor()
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
                public Task<int> Handle(
                    ProductQuery request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }
            """;

        // Act
        ImmutableArray<NotificationHandlerDescriptor> handlers = Discover(source);

        // Assert
        _ = handlers.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WhenHandlerImplementsRequestAndNotificationInterfaces_ReturnsOnlyNotificationDescriptor()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record ProductQuery : IRequest<int>;

            public sealed record ProductCreatedEvent : INotification;

            internal sealed class ProductHandler :
                IRequestHandler<ProductQuery, int>,
                INotificationHandler<ProductCreatedEvent>
            {
                public Task<int> Handle(
                    ProductQuery request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }

                public Task Handle(
                    ProductCreatedEvent notification,
                    CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        NotificationHandlerDescriptor handler = DiscoverSingle(source);

        // Assert
        _ = handler.ServiceType.Should()
            .Be("global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>");
    }

    [Fact]
    public void Discover_WhenNotificationAndHandlerAreDiscovered_ReturnsMatchingServiceIdentity()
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
        NotificationHandlerDiscoveryTestGenerator generator = RunGenerator(source);

        // Assert
        _ = generator.Handlers.Should().ContainSingle();
        _ = generator.Notifications.Should().ContainSingle();

        _ = generator.Handlers[0].ServiceIdentity.Should()
            .Be(generator.Notifications[0].ServiceIdentity);
    }

    private static NotificationHandlerDescriptor DiscoverSingle(string source) => Discover(source).Single();

    private static ImmutableArray<NotificationHandlerDescriptor> Discover(string source)
    {
        NotificationHandlerDiscoveryTestGenerator generator = RunGenerator(source);

        return generator.Handlers.ToImmutableArray();
    }

    private static NotificationHandlerDiscoveryTestGenerator RunGenerator(string source)
    {
        CSharpCompilation compilation = DiscoveryCompilationFactory.Create(
            source,
            "NotificationHandler.cs");

        NotificationHandlerDiscoveryTestGenerator generator = new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        _ = result.Results.Should().ContainSingle();
        _ = result.Results[0].Exception.Should().BeNull();

        return generator;
    }

    private sealed class NotificationHandlerDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<NotificationHandlerDescriptor> Handlers { get; } = [];

        public List<NotificationDescriptor> Notifications { get; } = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<ImmutableArray<NotificationHandlerDescriptor>> handlers =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationHandlerDiscovery.IsCandidate,
                    NotificationHandlerDiscovery.Discover);

            IncrementalValuesProvider<NotificationDescriptor?> notifications =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationDiscovery.IsCandidate,
                    NotificationDiscovery.Discover);

            context.RegisterSourceOutput(
                handlers,
                (_, descriptors) => Handlers.AddRange(descriptors));

            context.RegisterSourceOutput(
                notifications,
                (_, notification) =>
                {
                    if (notification is not null)
                    {
                        Notifications.Add(notification);
                    }
                });
        }
    }
}
