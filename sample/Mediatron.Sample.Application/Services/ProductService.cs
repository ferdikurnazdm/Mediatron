using Mediatron.Sample.Application.Entities;

namespace Mediatron.Sample.Application.Services;

public interface IProductService
{
    Task<Guid> AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class ProductService : IProductService
{
    private readonly Dictionary<Guid, Product> _repo = [];


    public Task<Guid> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        _repo.Add(product.Id, product);

        return Task.FromResult(product.Id);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(_repo.GetValueOrDefault(id));

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _repo[product.Id] = product;

        return Task.CompletedTask;
    }

    public Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = _repo.Remove(id);

        return Task.CompletedTask;
    }
}
