namespace Mediatron.Sample.Application.Features.Products;

public sealed class DeleteProductCommandValidationBehavior
    : IPipelineBehavior<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        if (request.ProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product Id is empty",
                nameof(request));
        }

        await next();
    }
}