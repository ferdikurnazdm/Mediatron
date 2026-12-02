
using System.Reflection;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;

namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed class NotificationRuntimeTests
{
    [Fact]
    public async Task PublishAsync_WhenNotificationHasNoHandlers_CompletesSuccessfully()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithoutHandlers");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenNotificationHasMultipleHandlers_ExecutesAllHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithMultipleHandlers");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenFirstHandlerIsRunning_WaitsBeforeExecutingSecondHandler()
    {
        // Act
        (bool secondStartedEarly, bool publishCompletedEarly, string[] executions) =
            await ExecuteAsync<(bool, bool, string[])>("VerifySequentialExecution");

        // Assert
        _ = secondStartedEarly.Should().BeFalse();
        _ = publishCompletedEarly.Should().BeFalse();

        _ = executions.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerThrowsException_PropagatesOriginalException()
    {
        // Act
        (bool sameException, string message, string[] executions) =
            await ExecuteAsync<(bool, string, string[])>("PublishWithException");

        // Assert
        _ = sameException.Should().BeTrue();
        _ = message.Should().Be("Notification handler failed.");
        _ = executions.Should().Equal("FirstHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerThrowsException_DoesNotExecuteRemainingHandlers()
    {
        // Act
        (bool sameException, string message, string[] executions) =
            await ExecuteAsync<(bool, string, string[])>("PublishWithException");

        // Assert
        _ = sameException.Should().BeTrue();
        _ = message.Should().NotBeNullOrWhiteSpace();

        _ = executions.Should().NotContain("SecondHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerIsCancelled_PropagatesOriginalCancellationToken()
    {
        // Act
        (bool cancelled, bool sameToken) =
            await ExecuteAsync<(bool, bool)>("PublishWithCancellation");

        // Assert
        _ = cancelled.Should().BeTrue();
        _ = sameToken.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenCancellationTokenIsNotProvided_PassesDefaultToken()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithDefaultToken");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenCancellationTokenIsProvided_PassesTokenToAllHandlers()
    {
        // Act
        bool result = await ExecuteAsync<bool>("PublishWithProvidedToken");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task PublishAsync_WhenHandlerIsRegisteredManually_ExecutesHandler()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithManualHandler");

        // Assert
        _ = result.Should().Equal("ManualHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenAdditionalHandlerIsRegisteredManually_ExecutesAllHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishWithAdditionalHandler");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted",
            "ManualHandler");
    }

    [Fact]
    public async Task PublishAsync_WhenNotificationIsPublishedTwice_ExecutesHandlersForEachPublish()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishTwice");

        // Assert
        _ = result.Should().Equal(
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted",
            "FirstStarted",
            "FirstCompleted",
            "SecondStarted",
            "SecondCompleted");
    }

    [Fact]
    public async Task PublishAsync_WhenDifferentNotificationIsPublished_DoesNotExecuteUnrelatedHandlers()
    {
        // Act
        string[] result = await ExecuteAsync<string[]>("PublishUnrelatedNotification");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public async Task AddMediatron_WhenNotificationHandlerIsResolvedWithinSameScope_ReusesInstance()
    {
        // Act
        bool result = await ExecuteAsync<bool>("VerifyScopedHandler");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task AddMediatron_WhenNotificationHandlerIsResolvedFromDifferentScopes_CreatesNewInstance()
    {
        // Act
        bool result = await ExecuteAsync<bool>("VerifyDifferentHandlerScopes");

        // Assert
        _ = result.Should().BeTrue();
    }

    private static async Task<TResult> ExecuteAsync<TResult>(string methodName)
    {
        Assembly assembly = CreateRuntimeAssembly();

        Type scenarioType = assembly.GetType("Application.NotificationScenarios")!;

        MethodInfo method = scenarioType.GetMethod(
            methodName,
            BindingFlags.Public | BindingFlags.Static)!;

        object? invocation = method.Invoke(null, null);

        _ = invocation.Should().NotBeNull();

        Task<TResult> task = (Task<TResult>)invocation!;

        return await task.WaitAsync(
            TimeSpan.FromSeconds(10),
            TestContext.Current.CancellationToken);
    }

    private static Assembly CreateRuntimeAssembly()
    {
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(RuntimeSource)
            .WithAssemblyName($"NotificationRuntimeTests_{Guid.NewGuid():N}");

        using MemoryStream stream = new();

        EmitResult result = compilation.Emit(
            stream,
            cancellationToken: TestContext.Current.CancellationToken);

        _ = result.Success.Should().BeTrue(
            string.Join(
                Environment.NewLine,
                result.Diagnostics.Select(diagnostic => diagnostic.ToString())));

        return Assembly.Load(stream.ToArray());
    }

    private const string RuntimeSource = """
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;
        using Microsoft.Extensions.DependencyInjection;

        namespace Application;

        public sealed record ProductEvent : INotification;

        public sealed record EmptyEvent : INotification;

        public sealed record CancellationEvent : INotification;

        public sealed record FailureEvent : INotification;

        public sealed class ExecutionState
        {
            public List<string> Executions { get; } = new();

            public List<CancellationToken> Tokens { get; } = new();

            public InvalidOperationException Exception { get; } =
                new("Notification handler failed.");

            public TaskCompletionSource<bool>? Gate { get; set; }
        }

        internal sealed class FirstProductHandler : INotificationHandler<ProductEvent>
        {
            private readonly ExecutionState _state;

            public FirstProductHandler(ExecutionState state)
            {
                _state = state;
            }

            public async Task Handle(
                ProductEvent notification,
                CancellationToken cancellationToken)
            {
                _state.Tokens.Add(cancellationToken);
                _state.Executions.Add("FirstStarted");

                if (_state.Gate is not null)
                {
                    await _state.Gate.Task.WaitAsync(cancellationToken);
                }

                _state.Executions.Add("FirstCompleted");
            }
        }

        internal sealed class SecondProductHandler : INotificationHandler<ProductEvent>
        {
            private readonly ExecutionState _state;

            public SecondProductHandler(ExecutionState state)
            {
                _state = state;
            }

            public Task Handle(
                ProductEvent notification,
                CancellationToken cancellationToken)
            {
                _state.Tokens.Add(cancellationToken);
                _state.Executions.Add("SecondStarted");
                _state.Executions.Add("SecondCompleted");

                return Task.CompletedTask;
            }
        }

        internal sealed class CancellationHandler : INotificationHandler<CancellationEvent>
        {
            public Task Handle(
                CancellationEvent notification,
                CancellationToken cancellationToken)
            {
                return Task.Delay(Timeout.Infinite, cancellationToken);
            }
        }

        internal sealed class FirstFailureHandler : INotificationHandler<FailureEvent>
        {
            private readonly ExecutionState _state;

            public FirstFailureHandler(ExecutionState state)
            {
                _state = state;
            }

            public Task Handle(
                FailureEvent notification,
                CancellationToken cancellationToken)
            {
                _state.Executions.Add("FirstHandler");

                return Task.FromException(_state.Exception);
            }
        }

        internal sealed class SecondFailureHandler : INotificationHandler<FailureEvent>
        {
            private readonly ExecutionState _state;

            public SecondFailureHandler(ExecutionState state)
            {
                _state = state;
            }

            public Task Handle(
                FailureEvent notification,
                CancellationToken cancellationToken)
            {
                _state.Executions.Add("SecondHandler");

                return Task.CompletedTask;
            }
        }

        internal sealed class ManualHandler<TNotification> : INotificationHandler<TNotification>
            where TNotification : INotification
        {
            private readonly ExecutionState _state;

            public ManualHandler(ExecutionState state)
            {
                _state = state;
            }

            public Task Handle(
                TNotification notification,
                CancellationToken cancellationToken)
            {
                _state.Executions.Add("ManualHandler");

                return Task.CompletedTask;
            }
        }

        public static class NotificationScenarios
        {
            public static async Task<bool> PublishWithoutHandlers()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new EmptyEvent());

                return state.Executions.Count == 0;
            }

            public static async Task<string[]> PublishWithMultipleHandlers()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new ProductEvent());

                return state.Executions.ToArray();
            }

            public static async Task<(bool, bool, string[])> VerifySequentialExecution()
            {
                ExecutionState state = new();

                TaskCompletionSource<bool> gate = new(
                    TaskCreationOptions.RunContinuationsAsynchronously);

                state.Gate = gate;

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                Task publishTask = mediator.PublishAsync(new ProductEvent());

                bool secondStartedEarly = state.Executions.Contains("SecondStarted");

                bool publishCompletedEarly = publishTask.IsCompleted;

                gate.SetResult(true);

                await publishTask;

                return (
                    secondStartedEarly,
                    publishCompletedEarly,
                    state.Executions.ToArray());
            }

            public static async Task<(bool, string, string[])> PublishWithException()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                try
                {
                    await mediator.PublishAsync(new FailureEvent());
                }
                catch (InvalidOperationException exception)
                {
                    return (
                        ReferenceEquals(exception, state.Exception),
                        exception.Message,
                        state.Executions.ToArray());
                }

                return (
                    false,
                    string.Empty,
                    state.Executions.ToArray());
            }

            public static async Task<(bool, bool)> PublishWithCancellation()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                using CancellationTokenSource cancellationTokenSource = new();

                Task publishTask = mediator.PublishAsync(
                    new CancellationEvent(),
                    cancellationTokenSource.Token);

                cancellationTokenSource.Cancel();

                try
                {
                    await publishTask.WaitAsync(TimeSpan.FromSeconds(3));
                }
                catch (OperationCanceledException exception)
                {
                    return (
                        true,
                        exception.CancellationToken == cancellationTokenSource.Token);
                }

                return (false, false);
            }

            public static async Task<bool> PublishWithDefaultToken()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new ProductEvent());

                return state.Tokens.Count == 2 &&
                       state.Tokens.All(token => token == CancellationToken.None);
            }

            public static async Task<bool> PublishWithProvidedToken()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                using CancellationTokenSource cancellationTokenSource = new();

                await mediator.PublishAsync(
                    new ProductEvent(),
                    cancellationTokenSource.Token);

                return state.Tokens.Count == 2 &&
                       state.Tokens.All(token => token == cancellationTokenSource.Token);
            }

            public static async Task<string[]> PublishWithManualHandler()
            {
                ExecutionState state = new();

                ServiceCollection services = CreateServices(state);

                services.AddScoped<
                    INotificationHandler<EmptyEvent>,
                    ManualHandler<EmptyEvent>>();

                await using ServiceProvider provider = services.BuildServiceProvider();

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new EmptyEvent());

                return state.Executions.ToArray();
            }

            public static async Task<string[]> PublishWithAdditionalHandler()
            {
                ExecutionState state = new();

                ServiceCollection services = CreateServices(state);

                services.AddScoped<
                    INotificationHandler<ProductEvent>,
                    ManualHandler<ProductEvent>>();

                await using ServiceProvider provider = services.BuildServiceProvider();

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new ProductEvent());

                return state.Executions.ToArray();
            }

            public static async Task<string[]> PublishTwice()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new ProductEvent());

                await mediator.PublishAsync(new ProductEvent());

                return state.Executions.ToArray();
            }

            public static async Task<string[]> PublishUnrelatedNotification()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                IMediator mediator = ResolveMediator(scope);

                await mediator.PublishAsync(new EmptyEvent());

                return state.Executions.ToArray();
            }

            public static async Task<bool> VerifyScopedHandler()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope scope = provider.CreateAsyncScope();

                INotificationHandler<ProductEvent>[] first = scope.ServiceProvider
                    .GetServices<INotificationHandler<ProductEvent>>()
                    .ToArray();

                INotificationHandler<ProductEvent>[] second = scope.ServiceProvider
                    .GetServices<INotificationHandler<ProductEvent>>()
                    .ToArray();

                return first.Length == 2 &&
                       second.Length == 2 &&
                       ReferenceEquals(first[0], second[0]) &&
                       ReferenceEquals(first[1], second[1]);
            }

            public static async Task<bool> VerifyDifferentHandlerScopes()
            {
                ExecutionState state = new();

                await using ServiceProvider provider = CreateProvider(state);

                await using AsyncServiceScope firstScope = provider.CreateAsyncScope();

                await using AsyncServiceScope secondScope = provider.CreateAsyncScope();

                INotificationHandler<ProductEvent>[] first = firstScope.ServiceProvider
                    .GetServices<INotificationHandler<ProductEvent>>()
                    .ToArray();

                INotificationHandler<ProductEvent>[] second = secondScope.ServiceProvider
                    .GetServices<INotificationHandler<ProductEvent>>()
                    .ToArray();

                return first.Length == 2 &&
                       second.Length == 2 &&
                       !ReferenceEquals(first[0], second[0]) &&
                       !ReferenceEquals(first[1], second[1]);
            }

            private static IMediator ResolveMediator(AsyncServiceScope scope)
            {
                return scope.ServiceProvider.GetRequiredService<IMediator>();
            }

            private static ServiceCollection CreateServices(ExecutionState state)
            {
                ServiceCollection services = new();

                services.AddSingleton(state);

                services.AddMediatron();

                return services;
            }

            private static ServiceProvider CreateProvider(ExecutionState state)
            {
                return CreateServices(state).BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateScopes = true,
                        ValidateOnBuild = true
                    });
            }
        }
        """;
}
