namespace Mediatron.Sample.Application.Features.Products;

public sealed record CancellationTestCommand : IRequest;

internal sealed class CancellationTestCommandHandler
    : IRequestHandler<CancellationTestCommand>
{
    public async Task Handle(
        CancellationTestCommand request,
        CancellationToken cancellationToken)
            => await Task.Delay(Timeout.Infinite, cancellationToken);
}
