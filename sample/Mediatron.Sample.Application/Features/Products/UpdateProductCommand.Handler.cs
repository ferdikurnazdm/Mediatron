namespace Mediatron.Sample.Application.Features.Products;

public sealed class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, UpdateProductCommandResponse>
{
    public Task<UpdateProductCommandResponse> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
            => Task.FromResult(new UpdateProductCommandResponse { Id = 1 });
}
