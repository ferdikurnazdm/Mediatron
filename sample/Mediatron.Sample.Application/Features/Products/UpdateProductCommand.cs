namespace Mediatron.Sample.Application.Features.Products;

public sealed record class UpdateProductCommand(int id)
    : IRequest<UpdateProductCommandResponse>;

public sealed class UpdateProductCommandResponse
{
    public int Id { get; set; }
}
