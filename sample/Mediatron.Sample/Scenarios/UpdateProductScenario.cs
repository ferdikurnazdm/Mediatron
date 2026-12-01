using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class UpdateProductScenario
{
    private readonly IMediator _mediator;

    public UpdateProductScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task<UpdateProductCommandResponse> ScenarioWithoutCancellationToken(int id)
    {
        Console.WriteLine("[SCENARIO] for IRequest<UpdateProductCommandResponse> started without cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        UpdateProductCommand updateCommand = new(id);

        UpdateProductCommandResponse response = await _mediator.SendAsync(updateCommand);

        Console.WriteLine("[INFO] scenario complated\n");

        return response;
    }

    public async Task<UpdateProductCommandResponse> ScenarioWithCancellationToken(
        int id,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("[SCENARIO] for IRequest<UpdateProductCommandResponse> started with cancallation token\n");

        Console.WriteLine("[INFO] scenario started\n");

        UpdateProductCommand updateCommand = new(id);

        UpdateProductCommandResponse response = await _mediator.SendAsync(updateCommand, cancellationToken);

        Console.WriteLine("[INFO] scenario complated\n");

        return response;
    }
}
