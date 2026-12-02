namespace Mediatron.SourceGenerators.UnitTest.Helpers;

internal static class GeneratedTestSources
{
    public const string Application = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public sealed record ProductQuery(int Id) : IRequest<int>;

        internal sealed class ProductHandler : IRequestHandler<ProductQuery, int>
        {
            public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
            {
                return Task.FromResult(request.Id);
            }
        }
        """;

    public const string VoidRequest = """

        public sealed record DeleteCommand : IRequest;

        internal sealed class DeleteHandler : IRequestHandler<DeleteCommand>
        {
            public Task Handle(DeleteCommand request, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

    public const string DuplicateHandler = """

        internal sealed class DuplicateHandler : IRequestHandler<ProductQuery, int>
        {
            public Task<int> Handle(ProductQuery request, CancellationToken cancellationToken)
            {
                return Task.FromResult(0);
            }
        }
        """;
}
