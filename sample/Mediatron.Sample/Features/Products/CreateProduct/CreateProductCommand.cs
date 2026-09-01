namespace Mediatron.Sample.Features.Products.CreateProduct;

public record CreateProductCommand(string Name, decimal Price)
    : IRequest<int>;



public sealed class CreateProductCommandValidator
{
    private readonly CreateProductCommand _command;

    public CreateProductCommandValidator(
        CreateProductCommand command)
    {
        _command = command;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(_command.Name))
        {
            throw new ArgumentException(
                "Ürün adı boş olamaz.",
                nameof(_command.Name));
        }

        if (_command.Price is < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(_command.Price),
                "Fiyat 0'dan küçük olamaz.");
        }
    }
}