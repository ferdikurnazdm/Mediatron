
namespace Mediatron.Sample.Application.Features.Products;

/// <summary>
/// Validates product creation requests before handler execution.
/// </summary>
public sealed class CreateProductCommandValidationBehavior
    : IPipelineBehavior<CreateProductCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(
        CreateProductCommand request,
        RequestHandlerDelegate<Guid> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[ValidationBehavior] Validating CreateProductCommand.");

        CreateProductCommandValidator validator = new(request);

        try
        {
            validator.Validate();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Console.WriteLine($"[ValidationBehavior] Validation failed: {exception.Message}");

            throw;
        }

        Console.WriteLine("[ValidationBehavior] Validation succeeded.");

        return next();
    }
}
