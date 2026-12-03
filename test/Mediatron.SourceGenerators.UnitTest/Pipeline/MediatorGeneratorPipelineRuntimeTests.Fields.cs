namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineRuntimeTests
{
    private const string ApplicationSource = """
        using Mediatron;
        using System.Collections.Generic;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        public sealed record DeleteCommand : IRequest;

        public sealed record CreateCommand : IRequest<int>;

        public sealed record ProductCreatedEvent : INotification;

        internal sealed class DeleteCommandHandler(List<string> executionOrder)
            : IRequestHandler<DeleteCommand>
        {
            public Task Handle(
                DeleteCommand request,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("DeleteHandler");

                return Task.CompletedTask;
            }
        }

        internal sealed class CreateCommandHandler(List<string> executionOrder)
            : IRequestHandler<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("CreateHandler");

                return Task.FromResult(42);
            }
        }

        internal sealed class ProductCreatedEventHandler(List<string> executionOrder)
            : INotificationHandler<ProductCreatedEvent>
        {
            public Task Handle(
                ProductCreatedEvent notification,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("NotificationHandler");

                return Task.CompletedTask;
            }
        }
        """;

    private const string OpenVoidBehaviorSource = """
        internal sealed class LoggingBehavior<TRequest>(List<string> executionOrder)
            : IPipelineBehavior<TRequest>
            where TRequest : IRequest
        {
            public async Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("Logging.Before");

                await next();

                executionOrder.Add("Logging.After");
            }
        }
        """;

    private const string OpenResponseBehaviorSource = """
        internal sealed class LoggingBehavior<TRequest, TResponse>(List<string> executionOrder)
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public async Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("Logging.Before");

                TResponse response = await next();

                executionOrder.Add("Logging.After");

                return response;
            }
        }
        """;

    private const string ClosedResponseBehaviorSource = """
        internal sealed class CreateBehavior(List<string> executionOrder)
            : IPipelineBehavior<CreateCommand, int>
        {
            public async Task<int> Handle(
                CreateCommand request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                executionOrder.Add("CreateBehavior.Before");

                int response = await next();

                executionOrder.Add("CreateBehavior.After");

                return response;
            }
        }
        """;
}
