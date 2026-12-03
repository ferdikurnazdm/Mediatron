using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed partial class RuntimeMediatorTests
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
}
