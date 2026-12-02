using Mediatron.Sample.Application.Features.Products.Events;

namespace Mediatron.Sample.Scenarios;

internal sealed class SequentialExecutionScenario
{
    private readonly IMediator _mediator;

    public SequentialExecutionScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        Console.WriteLine("[SCENARIO] Sequential notification execution");

        await _mediator.PublishAsync(new ProductCreatedEvent(1, "Laptop"));

        Console.WriteLine("[SUCCESS] Notification completed.");
    }
}
