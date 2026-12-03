using System.Reflection;
using System.Runtime.Loader;

using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed partial class CrossAssemblyTests
{


    [Fact]
    public void Generate_WhenConsumerReferencesGeneratedApplication_DoesNotGenerateAnotherMediator()
    {
        // Arrange
        Compilation application = GeneratedCompilationFactory
            .GenerateCompilation(GeneratedTestSources.Application);

        CSharpCompilation consumer = CreateConsumer(application);

        // Act
        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver()
            .RunGenerators(
                consumer,
                TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();

        GeneratedCompilationFactory.AssertNoErrors(
            consumer.GetDiagnostics(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SendAsync_WhenCalledFromConsumerAssembly_ReturnsHandlerResponse()
    {
        // Arrange
        Compilation application = GeneratedCompilationFactory
            .GenerateCompilation(GeneratedTestSources.Application);

        CSharpCompilation consumer = CreateConsumer(application);

        AssemblyLoadContext context = new(
            "CrossAssemblyTest", isCollectible: true);

        try
        {
            _ = GeneratedCompilationFactory.Load(
                context,
                GeneratedCompilationFactory.Emit(application));

            Assembly assembly = GeneratedCompilationFactory.Load(
                context,
                GeneratedCompilationFactory.Emit(consumer));

            MethodInfo method = assembly.GetType("Consumer")!
                .GetMethod("Execute")!;

            // Act
            Task<int> task = (Task<int>)method.Invoke(null, null)!;

            int result = await task.WaitAsync(
                TimeSpan.FromSeconds(10),
                TestContext.Current.CancellationToken);

            // Assert
            _ = result.Should().Be(42);
        }
        finally
        {
            context.Unload();
        }
    }

    [Fact]
    public void Generate_WhenNotificationIsPublishedFromAnotherAssembly_ProducesCompilableSource()
    {
        // Arrange
        const string applicationSource = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent(int ProductId) : INotification;

        internal sealed class ProductCreatedHandler : INotificationHandler<ProductCreatedEvent>
        {
            public Task Handle(
                ProductCreatedEvent notification,
                CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

        const string consumerSource = """
        using System.Threading;
        using System.Threading.Tasks;
        using Application;
        using Mediatron;

        namespace Consumer;

        public sealed class ProductService
        {
            private readonly IMediator _mediator;

            public ProductService(IMediator mediator)
            {
                _mediator = mediator;
            }

            public Task Execute(CancellationToken cancellationToken)
            {
                return _mediator.PublishAsync(
                    new ProductCreatedEvent(1),
                    cancellationToken);
            }
        }
        """;

        // Act
        CSharpCompilation compilation = CreateNotificationConsumerCompilation(
            applicationSource,
            consumerSource);

        // Assert
        _ = compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenNotificationIsNestedAndHandlerIsInternal_SupportsCrossAssemblyPublishing()
    {
        // Arrange
        const string applicationSource = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public static class ProductEvents
        {
            public sealed record Created(int ProductId) : INotification;

            internal sealed class Handler : INotificationHandler<Created>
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

        const string consumerSource = """
        using System.Threading.Tasks;
        using Application;
        using Mediatron;

        namespace Consumer;

        public sealed class ProductService
        {
            public Task Execute(IMediator mediator)
            {
                return mediator.PublishAsync(new ProductEvents.Created(1));
            }
        }
        """;

        // Act
        CSharpCompilation compilation = CreateNotificationConsumerCompilation(
            applicationSource,
            consumerSource);

        // Assert
        _ = compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenConsumerContainsNoLocalNotifications_DoesNotGenerateDuplicateMediator()
    {
        // Arrange
        const string applicationSource = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;
        """;

        const string consumerSource = """
        using System.Threading.Tasks;
        using Application;
        using Mediatron;

        namespace Consumer;

        public sealed class ProductService
        {
            public Task Execute(IMediator mediator)
            {
                return mediator.PublishAsync(new ProductCreatedEvent());
            }
        }
        """;

        CSharpCompilation compilation = CreateNotificationConsumerCompilation(
            applicationSource,
            consumerSource);

        // Act
        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: false)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenConsumerRegistersGeneratedMediator_ProducesCompilableSource()
    {
        // Arrange
        const string applicationSource = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;
        """;

        const string consumerSource = """
        using System.Threading.Tasks;
        using Application;
        using Mediatron;
        using Microsoft.Extensions.DependencyInjection;

        namespace Consumer;

        public static class Startup
        {
            public static async Task Execute()
            {
                ServiceCollection services = new();

                services.AddMediatron();

                await using ServiceProvider provider = services.BuildServiceProvider();

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                await mediator.PublishAsync(new ProductCreatedEvent());
            }
        }
        """;

        // Act
        CSharpCompilation compilation = CreateNotificationConsumerCompilation(
            applicationSource,
            consumerSource);

        // Assert
        _ = compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenConsumerUsesRequestAndNotification_SupportsBothMethods()
    {
        // Arrange
        string applicationSource = GeneratedTestSources.Application + """

        public sealed record ProductCreatedEvent : INotification;
        """;

        const string consumerSource = """
        using System.Threading.Tasks;
        using Application;
        using Mediatron;

        namespace Consumer;

        public sealed class ProductService
        {
            public async Task<int> Execute(IMediator mediator)
            {
                int result = await mediator.SendAsync(new ProductQuery(1));

                await mediator.PublishAsync(new ProductCreatedEvent());

                return result;
            }
        }
        """;

        // Act
        CSharpCompilation compilation = CreateNotificationConsumerCompilation(
            applicationSource,
            consumerSource);

        // Assert
        _ = compilation.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .Should().BeEmpty();
    }
}
