using System.Reflection;
using System.Runtime.Loader;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed class RuntimeMediatorTests
{
    private const string Source = """
        using System;
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;
        using Microsoft.Extensions.DependencyInjection;
        using Microsoft.Extensions.DependencyInjection.Extensions;

        namespace Application;

        public sealed record Query(int Value) : IRequest<int>;
        public sealed record Command : IRequest;
        public sealed record CancelQuery : IRequest<int>;
        public sealed record CancelCommand : IRequest;
        public sealed record FailingQuery : IRequest<int>;
        public sealed record ScopeQuery : IRequest<Guid>;
        public sealed record NullableQuery : IRequest<string?>;

        internal sealed class QueryHandler : IRequestHandler<Query, int>
        {
            public Task<int> Handle(Query request, CancellationToken cancellationToken)
            {
                return Task.FromResult(request.Value);
            }
        }

        internal sealed class CommandHandler : IRequestHandler<Command>
        {
            public int Calls { get; private set; }

            public Task Handle(Command request, CancellationToken cancellationToken)
            {
                Calls++;
                return Task.CompletedTask;
            }
        }

        internal sealed class CancellationHandler :
            IRequestHandler<CancelQuery, int>, IRequestHandler<CancelCommand>
        {
            public async Task<int> Handle(CancelQuery request, CancellationToken cancellationToken)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
                return 0;
            }

            public Task Handle(CancelCommand request, CancellationToken cancellationToken)
            {
                return Task.Delay(Timeout.Infinite, cancellationToken);
            }
        }

        internal sealed class FailingHandler : IRequestHandler<FailingQuery, int>
        {
            public Task<int> Handle(FailingQuery request, CancellationToken cancellationToken)
            {
                return Task.FromException<int>(new InvalidOperationException("Handler failure"));
            }
        }

        internal sealed class ScopeHandler : IRequestHandler<ScopeQuery, Guid>
        {
            private readonly Guid _id = Guid.NewGuid();

            public Task<Guid> Handle(ScopeQuery request, CancellationToken cancellationToken)
            {
                return Task.FromResult(_id);
            }
        }

        internal sealed class NullableHandler : IRequestHandler<NullableQuery, string?>
        {
            public Task<string?> Handle(NullableQuery request, CancellationToken cancellationToken)
            {
                return Task.FromResult<string?>(null);
            }
        }

        public static class RuntimeProbe
        {
            public static async Task<int> Response()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                return await mediator.SendAsync(new Query(42));
            }

            public static async Task<int> VoidRequest()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new Command());
                CommandHandler handler = (CommandHandler)scope.ServiceProvider
                    .GetRequiredService<IRequestHandler<Command>>();
                return handler.Calls;
            }

            public static async Task MissingHandler()
            {
                using ServiceProvider provider = CreateProvider(services =>
                    services.RemoveAll<IRequestHandler<Query, int>>());
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new Query(1));
            }

            public static async Task DuplicateHandler()
            {
                using ServiceProvider provider = CreateProvider(services =>
                    services.AddScoped<IRequestHandler<Query, int>, QueryHandler>());
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new Query(1));
            }

            public static async Task MissingVoidHandler()
            {
                using ServiceProvider provider = CreateProvider(services =>
                    services.RemoveAll<IRequestHandler<Command>>());
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new Command());
            }

            public static async Task DuplicateVoidHandler()
            {
                using ServiceProvider provider = CreateProvider(services =>
                    services.AddScoped<IRequestHandler<Command>, CommandHandler>());
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new Command());
            }

            public static async Task CancelResponse(CancellationToken token)
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new CancelQuery(), token);
            }

            public static async Task CancelVoid(CancellationToken token)
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new CancelCommand(), token);
            }

            public static async Task HandlerFailure()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.SendAsync(new FailingQuery());
            }

            public static async Task<bool> SameScope()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator first = scope.ServiceProvider.GetRequiredService<IMediator>();
                IMediator second = scope.ServiceProvider.GetRequiredService<IMediator>();
                return ReferenceEquals(first, second) &&
                    await first.SendAsync(new ScopeQuery()) == await second.SendAsync(new ScopeQuery());
            }

            public static async Task<bool> DifferentScopes()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope firstScope = provider.CreateScope();
                using IServiceScope secondScope = provider.CreateScope();
                IMediator first = firstScope.ServiceProvider.GetRequiredService<IMediator>();
                IMediator second = secondScope.ServiceProvider.GetRequiredService<IMediator>();
                return !ReferenceEquals(first, second) &&
                    await first.SendAsync(new ScopeQuery()) != await second.SendAsync(new ScopeQuery());
            }

            public static async Task<string?> NullableResponse()
            {
                using ServiceProvider provider = CreateProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                return await mediator.SendAsync(new NullableQuery());
            }

            private static ServiceProvider CreateProvider(Action<IServiceCollection>? configure = null)
            {
                ServiceCollection services = new();
                services.AddMediatron();
                configure?.Invoke(services);
                return services.BuildServiceProvider(validateScopes: true);
            }
        }
        """;

    private static readonly Lazy<byte[]> AssemblyBytes = new(() =>
        GeneratedCompilationFactory.Emit(GeneratedCompilationFactory.GenerateCompilation(Source)));

    [Fact]
    public async Task SendAsync_WhenResponseRequestIsSent_ReturnsHandlerResponse()
    {
        // Act
        int result = await Execute<int>("Response");

        // Assert
        _ = result.Should().Be(42);
    }

    [Fact]
    public async Task SendAsync_WhenVoidRequestIsSent_InvokesHandlerOnce()
    {
        // Act
        int result = await Execute<int>("VoidRequest");

        // Assert
        _ = result.Should().Be(1);
    }

    [Theory]
    [InlineData("MissingHandler", "No handler registered for")]
    [InlineData("DuplicateHandler", "Multiple handlers registered for")]
    [InlineData("MissingVoidHandler", "No handler registered for")]
    [InlineData("DuplicateVoidHandler", "Multiple handlers registered for")]
    public async Task SendAsync_WhenHandlerRegistrationIsInvalid_ThrowsInvalidOperationException(
        string methodName, string expectedMessage)
    {
        // Arrange
        Func<Task> action = () => Execute(methodName);

        // Act & Assert
        _ = await action.Should().ThrowAsync<InvalidOperationException>().WithMessage(expectedMessage + "*");
    }

    [Theory]
    [InlineData("CancelResponse")]
    [InlineData("CancelVoid")]
    public async Task SendAsync_WhenTokenIsCancelled_PropagatesOriginalToken(string methodName)
    {
        // Arrange
        using CancellationTokenSource source = new();
        source.Cancel();
        Func<Task> action = () => Execute(methodName, source.Token);

        // Act
        OperationCanceledException exception = (await action.Should()
            .ThrowAsync<OperationCanceledException>()).Which;

        // Assert
        _ = exception.CancellationToken.Should().Be(source.Token);
    }

    [Theory]
    [InlineData("CancelResponse")]
    [InlineData("CancelVoid")]
    public async Task SendAsync_WhenHandlerIsRunning_PropagatesCancellation(string methodName)
    {
        // Arrange
        using CancellationTokenSource source = new();

        // Act
        Task task = Execute(methodName, source.Token);
        source.Cancel();
        Func<Task> action = () => task;

        // Assert
        OperationCanceledException exception = (await action.Should()
            .ThrowAsync<OperationCanceledException>()).Which;
        _ = exception.CancellationToken.Should().Be(source.Token);
    }

    [Fact]
    public async Task SendAsync_WhenHandlerFails_PropagatesOriginalException()
    {
        // Arrange
        Func<Task> action = () => Execute("HandlerFailure");

        // Act & Assert
        _ = await action.Should().ThrowAsync<InvalidOperationException>().WithMessage("Handler failure");
    }

    [Fact]
    public async Task SendAsync_WhenResolvedWithinSameScope_ReusesScopedInstances()
    {
        // Act
        bool result = await Execute<bool>("SameScope");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task SendAsync_WhenResolvedWithinDifferentScopes_UsesDifferentScopedInstances()
    {
        // Act
        bool result = await Execute<bool>("DifferentScopes");

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public async Task SendAsync_WhenHandlerReturnsNull_ReturnsNull()
    {
        // Act
        string? result = await Execute<string?>("NullableResponse");

        // Assert
        _ = result.Should().BeNull();
    }

    private static async Task Execute(string methodName, params object[] arguments)
    {
        AssemblyLoadContext context = new("RuntimeMediatorTest", isCollectible: true);

        try
        {
            Assembly assembly = GeneratedCompilationFactory.Load(context, AssemblyBytes.Value);
            MethodInfo method = assembly.GetType("Application.RuntimeProbe")!.GetMethod(methodName)!;
            Task task = (Task)method.Invoke(null, arguments)!;
            await task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        finally
        {
            context.Unload();
        }
    }

    private static async Task<T> Execute<T>(string methodName)
    {
        AssemblyLoadContext context = new("RuntimeMediatorTest", isCollectible: true);

        try
        {
            Assembly assembly = GeneratedCompilationFactory.Load(context, AssemblyBytes.Value);
            MethodInfo method = assembly.GetType("Application.RuntimeProbe")!.GetMethod(methodName)!;
            Task<T> task = (Task<T>)method.Invoke(null, null)!;
            return await task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        finally
        {
            context.Unload();
        }
    }
}
