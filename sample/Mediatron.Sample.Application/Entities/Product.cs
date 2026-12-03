namespace Mediatron.Sample.Application.Entities;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string? Name { get; set; }

    public int Price { get; set; }

    public Product(
        string name,
        int price)
    {
        Name = name;
        Price = price;
    }
}
