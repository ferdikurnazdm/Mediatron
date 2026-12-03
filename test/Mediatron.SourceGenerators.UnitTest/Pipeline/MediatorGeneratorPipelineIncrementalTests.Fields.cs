namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineIncrementalTests
{
    private const string ApplicationSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        public sealed record CreateCommand : IRequest<int>;

        public sealed record DeleteCommand : IRequest;

        public sealed record ProductCreatedEvent : INotification;

        internal sealed class CreateCommandHandler
            : IRequestHandler<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(42);
            }
        }

        internal sealed class DeleteCommandHandler
            : IRequestHandler<DeleteCommand>
        {
            public Task Handle(
                DeleteCommand request,
                CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

    private const string FirstBehaviorSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        internal sealed class LoggingBehavior<TRequest, TResponse>
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

    private const string SecondBehaviorSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        internal sealed class ValidationBehavior<TRequest, TResponse>
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;
}
