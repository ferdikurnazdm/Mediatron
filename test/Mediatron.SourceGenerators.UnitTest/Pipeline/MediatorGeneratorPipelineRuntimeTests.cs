using System.Reflection;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineRuntimeTests
{
    [Fact]
    public void Generate_WithPipelineBehaviors_ProducesCompilableAssembly()
    {
        // Arrange
        string source = string.Join(
            "\n",
            ApplicationSource,
            OpenVoidBehaviorSource,
            OpenResponseBehaviorSource,
            ClosedResponseBehaviorSource);

        // Act
        Assembly assembly = Compile(source);

        // Assert
        _ = assembly.GetType("Mediatron.IMediator").Should().NotBeNull();

        _ = assembly.GetType("Mediatron.Mediator").Should().NotBeNull();

        _ = assembly.GetType("Mediatron.ServiceCollectionExtensions")
            .Should().NotBeNull();
    }

    [Fact]
    public async Task SendAsync_WithOpenVoidBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        string source = ApplicationSource + "\n" + OpenVoidBehaviorSource;

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.DeleteCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await SendAsync(mediator, request, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "Logging.Before",
            "DeleteHandler",
            "Logging.After");
    }

    [Fact]
    public async Task SendAsync_WithOpenResponseBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        string source = ApplicationSource + "\n" + OpenResponseBehaviorSource;

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "Logging.Before",
            "CreateHandler",
            "Logging.After");
    }

    [Fact]
    public async Task SendAsync_WithClosedResponseBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        string source = ApplicationSource + "\n" + ClosedResponseBehaviorSource;

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "CreateBehavior.Before",
            "CreateHandler",
            "CreateBehavior.After");
    }

    [Fact]
    public async Task SendAsync_WithOpenAndClosedBehaviors_ExecutesBehaviorsInRegistrationOrder()
    {
        // Arrange
        string source = string.Join(
            "\n",
            ApplicationSource,
            OpenResponseBehaviorSource,
            ClosedResponseBehaviorSource);

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "Logging.Before",
            "CreateBehavior.Before",
            "CreateHandler",
            "CreateBehavior.After",
            "Logging.After");
    }

    [Fact]
    public async Task SendAsync_WithoutMatchingBehavior_ExecutesHandlerDirectly()
    {
        // Arrange
        string source = ApplicationSource + "\n" + ClosedResponseBehaviorSource;

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.DeleteCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await SendAsync(mediator, request, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("DeleteHandler");
    }

    [Fact]
    public async Task PublishAsync_WithPipelineBehaviors_ExecutesOnlyNotificationHandler()
    {
        // Arrange
        string source = string.Join(
            "\n",
            ApplicationSource,
            OpenVoidBehaviorSource,
            OpenResponseBehaviorSource,
            ClosedResponseBehaviorSource);

        Assembly assembly = Compile(source);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object notification = CreateInstance(
            assembly,
            "Application.ProductCreatedEvent");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PublishAsync(mediator, notification, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("NotificationHandler");
    }


    [Fact]
    public async Task SendAsync_WithShortCircuitBehavior_ReturnsBehaviorResponseWithoutExecutingHandler()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class CacheBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("CacheHit");

                return Task.FromResult(100);
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(100);

        _ = executionOrder.Should().Equal("CacheHit");
    }

    [Fact]
    public async Task SendAsync_WithResponseModificationBehavior_ReturnsModifiedResponse()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class ResponseModificationBehavior
            : IPipelineBehavior<CreateCommand, int>
        {
            public async Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                int response = await next();

                return response * 2;
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(84);

        _ = executionOrder.Should().Equal("CreateHandler");
    }

    [Fact]
    public async Task SendAsync_WithIncompatibleGenericConstraint_SkipsBehavior()
    {
        // Arrange
        const string behaviorSource = """
        public interface ITransactionalRequest : IRequest;

        internal sealed class TransactionBehavior<TRequest>
            : IPipelineBehavior<TRequest>
            where TRequest : ITransactionalRequest
        {
            public Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                throw new System.InvalidOperationException(
                    "The incompatible behavior must not execute.");
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.DeleteCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await SendAsync(mediator, request, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("DeleteHandler");
    }

    [Fact]
    public async Task SendAsync_WithCompatibleGenericConstraint_ExecutesBehavior()
    {
        // Arrange
        const string behaviorSource = """
        public interface ITransactionalRequest : IRequest;

        internal sealed class TransactionBehavior<TRequest>(List<string> executionOrder)
            : IPipelineBehavior<TRequest>
            where TRequest : ITransactionalRequest
        {
            public async Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("Transaction.Before");

                await next();

                executionOrder.Add("Transaction.After");
            }
        }
        """;

        string source = ApplicationSource.Replace(
            "DeleteCommand : IRequest;",
            "DeleteCommand : ITransactionalRequest;");

        Assembly assembly = Compile(source + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.DeleteCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await SendAsync(mediator, request, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "Transaction.Before",
            "DeleteHandler",
            "Transaction.After");
    }

    [Fact]
    public async Task SendAsync_WhenValidationFails_DoesNotExecuteHandler()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class ValidationBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("Validation");

                return Task.FromException<int>(
                    new System.InvalidOperationException("Validation failed."));
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            SendAsync<int>(mediator, request, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Validation failed.");

        _ = executionOrder.Should().Equal("Validation");
    }

    [Fact]
    public async Task SendAsync_WhenHandlerThrowsException_ExecutesFinallyBlock()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class FinallyBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            public async Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("Before");

                try
                {
                    return await next();
                }
                finally
                {
                    executionOrder.Add("Finally");
                }
            }
        }
        """;

        string source = ApplicationSource.Replace(
            "return Task.FromResult(42);",
            """
        return Task.FromException<int>(
            new System.InvalidOperationException("Handler failed."));
        """);

        Assembly assembly = Compile(source + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            SendAsync<int>(mediator, request, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler failed.");

        _ = executionOrder.Should().Equal(
            "Before",
            "CreateHandler",
            "Finally");
    }

    [Fact]
    public async Task SendAsync_WhenCancellationIsRequested_PropagatesCancellationThroughPipeline()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class CancellationBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            public async Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add(
                    cancellationToken.IsCancellationRequested
                        ? "Behavior.Canceled"
                        : "Behavior.NotCanceled");

                try
                {
                    return await next();
                }
                finally
                {
                    executionOrder.Add("Finally");
                }
            }
        }
        """;

        string source = ApplicationSource.Replace(
            "return Task.FromResult(42);",
            "return Task.FromCanceled<int>(cancellationToken);");

        Assembly assembly = Compile(source + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        using CancellationTokenSource cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        cancellationTokenSource.Cancel();

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        // Act
        Func<Task> act = () =>
            SendAsync<int>(mediator, request, cancellationToken);

        // Assert
        _ = await act.Should().ThrowAsync<OperationCanceledException>();

        _ = executionOrder.Should().Equal(
            "Behavior.Canceled",
            "CreateHandler",
            "Finally");
    }

    [Fact]
    public async Task SendAsync_WithMultipleNextInvocations_ExecutesHandlerMultipleTimes()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class RetryBehavior
            : IPipelineBehavior<CreateCommand, int>
        {
            public async Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                int firstResponse = await next();
                int secondResponse = await next();

                return firstResponse + secondResponse;
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope scope = serviceProvider.CreateScope();

        object mediator = ResolveMediator(assembly, scope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await SendAsync<int>(
            mediator, request, cancellationToken);

        // Assert
        _ = response.Should().Be(84);

        _ = executionOrder.Should().Equal(
            "CreateHandler",
            "CreateHandler");
    }


    [Fact]
    public async Task SendAsync_WithScopedBehavior_ReusesInstanceWithinScope()
    {
        // Arrange
        const string behaviorSource = """
        internal sealed class ScopedBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            private int _invocationCount;

            public Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                _invocationCount++;

                executionOrder.Add($"Behavior.{_invocationCount}");

                return next();
            }
        }
        """;

        Assembly assembly = Compile(ApplicationSource + "\n" + behaviorSource);

        List<string> executionOrder = [];

        using ServiceProvider serviceProvider =
            CreateServiceProvider(assembly, executionOrder);

        using IServiceScope firstScope = serviceProvider.CreateScope();

        using IServiceScope secondScope = serviceProvider.CreateScope();

        object firstMediator = ResolveMediator(
            assembly, firstScope.ServiceProvider);

        object secondMediator = ResolveMediator(
            assembly, secondScope.ServiceProvider);

        object request = CreateInstance(assembly, "Application.CreateCommand");

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        _ = await SendAsync<int>(
            firstMediator, request, cancellationToken);

        _ = await SendAsync<int>(
            firstMediator, request, cancellationToken);

        _ = await SendAsync<int>(
            secondMediator, request, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "Behavior.1",
            "CreateHandler",
            "Behavior.2",
            "CreateHandler",
            "Behavior.1",
            "CreateHandler");
    }
}
