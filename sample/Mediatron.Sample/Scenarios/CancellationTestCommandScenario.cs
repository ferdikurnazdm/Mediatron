using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class CancellationTestCommandScenario
{
    private readonly IMediator _mediator;

    public CancellationTestCommandScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        using CancellationTokenSource tokenSource = new();

        tokenSource.CancelAfter(TimeSpan.FromMilliseconds(100));

        try
        {
            await _mediator
                .SendAsync(new CancellationTestCommand(), tokenSource.Token)
                .WaitAsync(TimeSpan.FromSeconds(3));

            Console.WriteLine("[FAILED] Void request cancellation.");
        }
        catch (OperationCanceledException exception)
            when (exception.CancellationToken == tokenSource.Token)
        {
            Console.WriteLine("[SUCCESS] Void request cancellation.");
        }
    }

}
