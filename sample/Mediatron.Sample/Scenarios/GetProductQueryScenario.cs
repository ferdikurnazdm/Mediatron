using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class GetProductQueryScenario
{
    private readonly IMediator _mediator;

    public GetProductQueryScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        GetProduct.Response response = await _mediator
            .SendAsync(new GetProduct.Query(1));

        Console.WriteLine($"Product ID: {response.Id}");

        Console.WriteLine($"Product Name: {response.Name}");

        List<string?> products = await _mediator
            .SendAsync(new GetProductNamesQuery());

        foreach (string? product in products)
        {
            Console.WriteLine(product ?? "NULL");
        }
    }
}
