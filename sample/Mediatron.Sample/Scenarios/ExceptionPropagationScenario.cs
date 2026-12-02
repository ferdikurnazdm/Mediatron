using Mediatron.Sample.Application.Features.Products.Events;

namespace Mediatron.Sample.Scenarios;

internal sealed class ExceptionPropagationScenario
{
    private readonly IMediator _mediator;

    public ExceptionPropagationScenario(IMediator mediator) => _mediator = mediator;

    public async Task ExecuteAsync()
    {
        Console.WriteLine("[SCENARIO] Notification exception propagation");

        try
        {
            await _mediator.PublishAsync(new NotificationExceptionTestEvent());

            Console.WriteLine("[FAILED] Exception was not propagated.");
        }
        catch (InvalidOperationException exception)
            when (exception.Message == "Notification handler failed.")
        {
            Console.WriteLine("[SUCCESS] Notification exception propagated.");
        }
    }
}
