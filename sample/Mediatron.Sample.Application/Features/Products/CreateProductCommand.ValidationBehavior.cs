
namespace Mediatron.Sample.Application.Features.Products;

/// <summary>
/// Validates product creation requests before handler execution.
/// </summary>
public sealed class CreateProductCommandValidationBehavior
    : IPipelineBehavior<CreateProductCommand, int>
{
    /// <inheritdoc />
    public Task<int> Handle(
        CreateProductCommand request,
        RequestHandlerDelegate<int> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[ValidationBehavior] Validating CreateProductCommand.");

        CreateProductCommandValidator validator = new(request);

        validator.Validate();

        Console.WriteLine("[ValidationBehavior] Validation completed.");

        return next();
    }
}
