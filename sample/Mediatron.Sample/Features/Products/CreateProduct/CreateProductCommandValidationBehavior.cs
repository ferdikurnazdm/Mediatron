namespace Mediatron.Sample.Features.Products.CreateProduct;

public sealed class CreateProductCommandValidationBehavior
    : IPipelineBehavior<CreateProductCommand, int>
{
    public async Task<int> Handle(
        CreateProductCommand request,
        RequestHandlerDelegate<int> next,
        CancellationToken cancellationToken)
    {
        if (request is CreateProductCommand command)
        {
            CreateProductCommandValidator validator =
                new(command);

            validator.Validate();
        }

        return await next();
    }
}
