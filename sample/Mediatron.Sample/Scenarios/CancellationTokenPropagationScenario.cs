using Mediatron.Sample.Application.Features.Products.Events;

namespace Mediatron.Sample.Scenarios;

internal sealed class CancellationTokenPropagationScenario
{
    private readonly IMediator _mediator;

    public CancellationTokenPropagationScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        using CancellationTokenSource ts = new();
        ts.CancelAfter(TimeSpan.FromMilliseconds(100));

        try
        {
            await _mediator
                .PublishAsync(
                    new NotificationCancellationTestEvent(),
                    ts.Token)
                .WaitAsync(TimeSpan.FromSeconds(3));

            Console.WriteLine("[FAILED] Notification cancellation.");
        }
        catch (OperationCanceledException exception)
            when (exception.CancellationToken == ts.Token)
        {
            Console.WriteLine("[SUCCESS] Notification cancellation.");
        }
    }
}
