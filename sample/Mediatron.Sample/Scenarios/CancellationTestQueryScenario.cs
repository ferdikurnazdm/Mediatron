using Mediatron.Sample.Application.Features.Products;

namespace Mediatron.Sample.Scenarios;

internal sealed class CancellationTestQueryScenario
{
    private readonly IMediator _mediator;

    public CancellationTestQueryScenario(IMediator mediator)
        => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        using CancellationTokenSource cancellationTokenSource = new();

        cancellationTokenSource.CancelAfter(TimeSpan.FromMilliseconds(100));

        try
        {
            _ = await _mediator
                .SendAsync(
                    new CancellationTestQuery(),
                    cancellationTokenSource.Token)
                .WaitAsync(TimeSpan.FromSeconds(3));

            Console.WriteLine("[FAILED] Response request cancellation.");
        }
        catch (OperationCanceledException exception)
            when (exception.CancellationToken == cancellationTokenSource.Token)
        {
            Console.WriteLine("[SUCCESS] Response request cancellation.");
        }
    }
}
