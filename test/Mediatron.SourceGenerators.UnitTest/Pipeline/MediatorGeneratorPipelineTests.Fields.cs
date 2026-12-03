namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineTests
{
    private const string ApplicationSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        public sealed record DeleteCommand : IRequest;

        public sealed record CreateCommand : IRequest<int>;

        public sealed record ProductCreatedEvent : INotification;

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
        """;

    private const string OpenVoidBehaviorSource = """
        internal sealed class LoggingBehavior<TRequest>
            : IPipelineBehavior<TRequest>
            where TRequest : IRequest
        {
            public Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

    private const string OpenResponseBehaviorSource = """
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

    private const string ClosedBehaviorSource = """
        internal sealed class CreateBehavior
            : IPipelineBehavior<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;
}
