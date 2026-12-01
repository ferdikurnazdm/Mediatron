using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class DeleteProductScenario
{
    private readonly IMediator _mediator;

    public DeleteProductScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ScenarioWithoutCancellationToken(int id)
    {
        Console.WriteLine("[SCENARIO] for IRequest started without cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        DeleteProductCommand deleteCommand = new(id);

        await _mediator.SendAsync(deleteCommand);

        Console.WriteLine("[INFO] scenario complated\n");
    }

    public async Task ScenarioWithCancellationToken(
        int id,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[SCENARIO] for IRequest started with cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        DeleteProductCommand deleteCommand = new(id);

        await _mediator.SendAsync(deleteCommand, cancellationToken);

        Console.WriteLine("[INFO] scenario complated\n");
    }
}
