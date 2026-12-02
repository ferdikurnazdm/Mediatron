using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.UnitTest;

public sealed class PipelineExecutorTests
{
    [Fact]
    public async Task ExecuteAsync_WithoutBehaviors_ExecutesHandler()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestRequest request = new();
        List<string> executionOrder = [];
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("Handler");
    }

    [Fact]
    public async Task ExecuteAsync_WithSingleBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new FirstBehavior(executionOrder))
            .BuildServiceProvider();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "First.Before",
            "Handler",
            "First.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithMultipleBehaviors_ExecutesBehaviorsInRegistrationOrder()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new FirstBehavior(executionOrder))
            .AddSingleton<IPipelineBehavior<TestRequest>>(new SecondBehavior(executionOrder))
            .BuildServiceProvider();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "First.Before",
            "Second.Before",
            "Handler",
            "Second.After",
            "First.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithShortCircuitBehavior_DoesNotExecuteHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new ShortCircuitBehavior(executionOrder))
            .BuildServiceProvider();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("ShortCircuit");
    }

    [Fact]
    public async Task ExecuteAsync_WithCancellationToken_PropagatesTokenToBehaviorAndHandler()
    {
        // Arrange
        CancellationTrackingBehavior behavior = new();
        CancellationTrackingHandler handler = new();

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(behavior)
            .BuildServiceProvider();

        TestRequest request = new();

        using CancellationTokenSource cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = behavior.ReceivedCancellationToken.Should().Be(cancellationToken);
        _ = handler.ReceivedCancellationToken.Should().Be(cancellationToken);
    }

    [Fact]
    public async Task ExecuteAsync_WhenHandlerThrowsException_PropagatesException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestRequest request = new();
        ThrowingHandler handler = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler exception.");
    }

    [Fact]
    public async Task ExecuteAsync_WhenBehaviorThrowsException_DoesNotExecuteHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new ThrowingBehavior())
            .BuildServiceProvider();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Behavior exception.");

        _ = executionOrder.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenHandlerThrowsException_ExecutesFinallyBlock()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new FinallyBehavior(executionOrder))
            .BuildServiceProvider();

        TestRequest request = new();
        ThrowingHandler handler = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler exception.");

        _ = executionOrder.Should().Equal("Before", "Finally");
    }

    [Fact]
    public async Task ExecuteAsync_WithMultipleNextInvocations_ExecutesHandlerMultipleTimes()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new MultipleInvocationBehavior())
            .BuildServiceProvider();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("Handler", "Handler");
    }

    [Fact]
    public void ExecuteAsync_WithNullServiceProvider_ThrowsArgumentNullException()
    {
        // Arrange
        TestRequest request = new();
        TestRequestHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync(null!, request, handler, cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("serviceProvider");
    }

    [Fact]
    public void ExecuteAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestRequestHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync<TestRequest>(
                serviceProvider,
                null!,
                handler,
                cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("request");
    }

    [Fact]
    public void ExecuteAsync_WithNullHandler_ThrowsArgumentNullException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestRequest request = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync(
                serviceProvider,
                request,
                null!,
                cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("handler");
    }


    [Fact]
    public async Task ExecuteAsync_WithOpenGenericBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton(executionOrder)
            .AddScoped(typeof(IPipelineBehavior<>), typeof(OpenGenericBehavior<>))
            .BuildServiceProvider();

        using IServiceScope scope = serviceProvider.CreateScope();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(
            scope.ServiceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "OpenGeneric.Before",
            "Handler",
            "OpenGeneric.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithOpenGenericResponseBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton(executionOrder)
            .AddScoped(typeof(IPipelineBehavior<,>), typeof(OpenGenericResponseBehavior<,>))
            .BuildServiceProvider();

        using IServiceScope scope = serviceProvider.CreateScope();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            scope.ServiceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "OpenGeneric.Before",
            "Handler",
            "OpenGeneric.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithOpenAndClosedGenericBehaviors_ExecutesBehaviorsInRegistrationOrder()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton(executionOrder)
            .AddScoped(typeof(IPipelineBehavior<>), typeof(OpenGenericBehavior<>))
            .AddSingleton<IPipelineBehavior<TestRequest>>(new FirstBehavior(executionOrder))
            .BuildServiceProvider();

        using IServiceScope scope = serviceProvider.CreateScope();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(
            scope.ServiceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal(
            "OpenGeneric.Before",
            "First.Before",
            "Handler",
            "First.After",
            "OpenGeneric.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithClosedAndOpenGenericResponseBehaviors_ExecutesBehaviorsInRegistrationOrder()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton(executionOrder)
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new FirstResponseBehavior(executionOrder))
            .AddScoped(typeof(IPipelineBehavior<,>), typeof(OpenGenericResponseBehavior<,>))
            .BuildServiceProvider();

        using IServiceScope scope = serviceProvider.CreateScope();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            scope.ServiceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "First.Before",
            "OpenGeneric.Before",
            "Handler",
            "OpenGeneric.After",
            "First.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithIncompatibleGenericConstraint_SkipsBehavior()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddScoped(typeof(IPipelineBehavior<>), typeof(ConstrainedBehavior<>))
            .BuildServiceProvider();

        using IServiceScope scope = serviceProvider.CreateScope();

        TestRequest request = new();
        TestRequestHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await PipelineExecutor.ExecuteAsync(
            scope.ServiceProvider, request, handler, cancellationToken);

        // Assert
        _ = executionOrder.Should().Equal("Handler");
    }

    [Fact]
    public async Task ExecuteAsync_WhenCancellationIsRequested_PropagatesCancellationAndExecutesFinallyBlock()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestRequest>>(new FinallyBehavior(executionOrder))
            .BuildServiceProvider();

        TestRequest request = new();
        CanceledHandler handler = new();

        using CancellationTokenSource cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        cancellationTokenSource.Cancel();

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should().ThrowAsync<OperationCanceledException>();
        _ = executionOrder.Should().Equal("Before", "Finally");
    }

    [Fact]
    public async Task ExecuteAsync_WhenResponseCancellationIsRequested_PropagatesCancellationAndExecutesFinallyBlock()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new FinallyResponseBehavior(executionOrder))
            .BuildServiceProvider();

        TestResponseRequest request = new();
        CanceledResponseHandler handler = new();

        using CancellationTokenSource cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        cancellationTokenSource.Cancel();

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should().ThrowAsync<OperationCanceledException>();
        _ = executionOrder.Should().Equal("Before", "Finally");
    }



    private sealed class OpenGenericBehavior<TRequest>(List<string> executionOrder)
        : IPipelineBehavior<TRequest>
        where TRequest : IRequest
    {
        public async Task Handle(
            TRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("OpenGeneric.Before");

            await next();

            executionOrder.Add("OpenGeneric.After");
        }
    }

    private sealed class OpenGenericResponseBehavior<TRequest, TResponse>(List<string> executionOrder)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("OpenGeneric.Before");

            TResponse response = await next();

            executionOrder.Add("OpenGeneric.After");

            return response;
        }
    }

    private interface IConstrainedRequest : IRequest;

    private sealed class ConstrainedBehavior<TRequest> : IPipelineBehavior<TRequest>
        where TRequest : IConstrainedRequest
    {
        public Task Handle(
            TRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken) => throw new InvalidOperationException("The incompatible behavior must not execute.");
    }

    private sealed class CanceledHandler : IRequestHandler<TestRequest>
    {
        public Task Handle(
            TestRequest request,
            CancellationToken cancellationToken) => Task.FromCanceled(cancellationToken);
    }

    private sealed class CanceledResponseHandler : IRequestHandler<TestResponseRequest, int>
    {
        public Task<int> Handle(
            TestResponseRequest request,
            CancellationToken cancellationToken) => Task.FromCanceled<int>(cancellationToken);
    }





    private sealed record TestRequest : IRequest;

    private sealed class TestRequestHandler(List<string> executionOrder)
        : IRequestHandler<TestRequest>
    {
        public Task Handle(TestRequest request, CancellationToken cancellationToken)
        {
            executionOrder.Add("Handler");

            return Task.CompletedTask;
        }
    }

    private sealed class FirstBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest>
    {
        public async Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("First.Before");

            await next();

            executionOrder.Add("First.After");
        }
    }

    private sealed class SecondBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest>
    {
        public async Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Second.Before");

            await next();

            executionOrder.Add("Second.After");
        }
    }

    private sealed class ShortCircuitBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest>
    {
        public Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("ShortCircuit");

            return Task.CompletedTask;
        }
    }

    private sealed class CancellationTrackingBehavior
        : IPipelineBehavior<TestRequest>
    {
        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            ReceivedCancellationToken = cancellationToken;

            return next();
        }
    }

    private sealed class CancellationTrackingHandler
        : IRequestHandler<TestRequest>
    {
        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task Handle(TestRequest request, CancellationToken cancellationToken)
        {
            ReceivedCancellationToken = cancellationToken;

            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingHandler : IRequestHandler<TestRequest>
    {
        public Task Handle(TestRequest request, CancellationToken cancellationToken) => throw new InvalidOperationException("Handler exception.");
    }

    private sealed class ThrowingBehavior : IPipelineBehavior<TestRequest>
    {
        public Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken) => throw new InvalidOperationException("Behavior exception.");
    }

    private sealed class FinallyBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestRequest>
    {
        public async Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Before");

            try
            {
                await next();
            }
            finally
            {
                executionOrder.Add("Finally");
            }
        }
    }

    private sealed class MultipleInvocationBehavior
        : IPipelineBehavior<TestRequest>
    {
        public async Task Handle(
            TestRequest request,
            RequestHandlerDelegate next,
            CancellationToken cancellationToken)
        {
            await next();

            await next();
        }
    }


    [Fact]
    public async Task ExecuteAsync_WithoutResponseBehaviors_ReturnsHandlerResponse()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);
    }

    [Fact]
    public async Task ExecuteAsync_WithSingleResponseBehavior_ExecutesBehaviorAroundHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new FirstResponseBehavior(executionOrder))
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "First.Before",
            "Handler",
            "First.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithMultipleResponseBehaviors_ExecutesBehaviorsInRegistrationOrder()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new FirstResponseBehavior(executionOrder))
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new SecondResponseBehavior(executionOrder))
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);

        _ = executionOrder.Should().Equal(
            "First.Before",
            "Second.Before",
            "Handler",
            "Second.After",
            "First.After");
    }

    [Fact]
    public async Task ExecuteAsync_WithShortCircuitResponseBehavior_ReturnsBehaviorResponse()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new ShortCircuitResponseBehavior(executionOrder))
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(100);
        _ = executionOrder.Should().Equal("ShortCircuit");
    }

    [Fact]
    public async Task ExecuteAsync_WithResponseModificationBehavior_ReturnsModifiedResponse()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new ResponseModificationBehavior())
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(84);
    }

    [Fact]
    public async Task ExecuteAsync_WithResponseCancellationToken_PropagatesTokenToBehaviorAndHandler()
    {
        // Arrange
        CancellationTrackingResponseBehavior behavior = new();
        CancellationTrackingResponseHandler handler = new();

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(behavior)
            .BuildServiceProvider();

        TestResponseRequest request = new();

        using CancellationTokenSource cancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(42);
        _ = behavior.ReceivedCancellationToken.Should().Be(cancellationToken);
        _ = handler.ReceivedCancellationToken.Should().Be(cancellationToken);
    }

    [Fact]
    public async Task ExecuteAsync_WhenResponseHandlerThrowsException_PropagatesException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestResponseRequest request = new();
        ThrowingResponseHandler handler = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler exception.");
    }

    [Fact]
    public async Task ExecuteAsync_WhenResponseBehaviorThrowsException_DoesNotExecuteHandler()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new ThrowingResponseBehavior())
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Behavior exception.");

        _ = executionOrder.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenResponseHandlerThrowsException_ExecutesFinallyBlock()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new FinallyResponseBehavior(executionOrder))
            .BuildServiceProvider();

        TestResponseRequest request = new();
        ThrowingResponseHandler handler = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Func<Task> act = () =>
            PipelineExecutor.ExecuteAsync(serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Handler exception.");

        _ = executionOrder.Should().Equal("Before", "Finally");
    }

    [Fact]
    public async Task ExecuteAsync_WithMultipleResponseNextInvocations_ExecutesHandlerMultipleTimes()
    {
        // Arrange
        List<string> executionOrder = [];

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<IPipelineBehavior<TestResponseRequest, int>>(
                new MultipleInvocationResponseBehavior())
            .BuildServiceProvider();

        TestResponseRequest request = new();
        TestResponseHandler handler = new(executionOrder);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        int response = await PipelineExecutor.ExecuteAsync(
            serviceProvider, request, handler, cancellationToken);

        // Assert
        _ = response.Should().Be(84);
        _ = executionOrder.Should().Equal("Handler", "Handler");
    }

    [Fact]
    public void ExecuteAsync_WithNullResponseServiceProvider_ThrowsArgumentNullException()
    {
        // Arrange
        TestResponseRequest request = new();
        TestResponseHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync(null!, request, handler, cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("serviceProvider");
    }

    [Fact]
    public void ExecuteAsync_WithNullResponseRequest_ThrowsArgumentNullException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestResponseHandler handler = new([]);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync<TestResponseRequest, int>(
                serviceProvider,
                null!,
                handler,
                cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("request");
    }

    [Fact]
    public void ExecuteAsync_WithNullResponseHandler_ThrowsArgumentNullException()
    {
        // Arrange
        using ServiceProvider serviceProvider = new ServiceCollection()
            .BuildServiceProvider();

        TestResponseRequest request = new();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Act
        Action act = () => _ = PipelineExecutor.ExecuteAsync<TestResponseRequest, int>(
                serviceProvider,
                request,
                null!,
                cancellationToken);

        // Assert
        _ = act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("handler");
    }




    private sealed record TestResponseRequest : IRequest<int>;

    private sealed class TestResponseHandler(List<string> executionOrder)
        : IRequestHandler<TestResponseRequest, int>
    {
        public Task<int> Handle(
            TestResponseRequest request,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Handler");

            return Task.FromResult(42);
        }
    }

    private sealed class FirstResponseBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public async Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("First.Before");

            int response = await next();

            executionOrder.Add("First.After");

            return response;
        }
    }

    private sealed class SecondResponseBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public async Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("Second.Before");

            int response = await next();

            executionOrder.Add("Second.After");

            return response;
        }
    }

    private sealed class ShortCircuitResponseBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            executionOrder.Add("ShortCircuit");

            return Task.FromResult(100);
        }
    }

    private sealed class ResponseModificationBehavior
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public async Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            int response = await next();

            return response * 2;
        }
    }

    private sealed class CancellationTrackingResponseBehavior
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            ReceivedCancellationToken = cancellationToken;

            return next();
        }
    }

    private sealed class CancellationTrackingResponseHandler
        : IRequestHandler<TestResponseRequest, int>
    {
        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task<int> Handle(
            TestResponseRequest request,
            CancellationToken cancellationToken)
        {
            ReceivedCancellationToken = cancellationToken;

            return Task.FromResult(42);
        }
    }

    private sealed class ThrowingResponseHandler
        : IRequestHandler<TestResponseRequest, int>
    {
        public Task<int> Handle(
            TestResponseRequest request,
            CancellationToken cancellationToken) => throw new InvalidOperationException("Handler exception.");
    }

    private sealed class ThrowingResponseBehavior
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken) => throw new InvalidOperationException("Behavior exception.");
    }

    private sealed class FinallyResponseBehavior(List<string> executionOrder)
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public async Task<int> Handle(
            TestResponseRequest request,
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

    private sealed class MultipleInvocationResponseBehavior
        : IPipelineBehavior<TestResponseRequest, int>
    {
        public async Task<int> Handle(
            TestResponseRequest request,
            RequestHandlerDelegate<int> next,
            CancellationToken cancellationToken)
        {
            int firstResponse = await next();
            int secondResponse = await next();

            return firstResponse + secondResponse;
        }
    }


}
