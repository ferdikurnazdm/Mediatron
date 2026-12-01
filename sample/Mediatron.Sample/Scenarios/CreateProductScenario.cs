using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class CreateProductScenario
{
    private readonly IMediator _mediator;

    public CreateProductScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task<int> ScenarioWithoutCancellationToken()
    {
        Console.WriteLine("[SCENARIO] for IRequest<int> started without cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        CreateProductCommand createCommand = new("Laptop", 35000m);

        int response = await _mediator.SendAsync(createCommand);

        Console.WriteLine("[INFO] scenario complated\n");

        return response;
    }

    public async Task<int> ScenarioWithCancellationToken(
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[SCENARIO] for IRequest<int> started with cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        CreateProductCommand createCommand = new("Laptop", 35000m);

        int response = await _mediator.SendAsync(createCommand, cancellationToken);

        Console.WriteLine("[INFO] scenario complated\n");

        return response;
    }
}
