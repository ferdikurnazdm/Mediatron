using System.Diagnostics;

namespace Mediatron.Sample.Application.Behaviors;

/// <summary>
/// Measures the execution time of requests without a response.
/// </summary>
/// <typeparam name="TRequest">The type of the request.</typeparam>
internal sealed class PerformanceCounterBehavior<TRequest>
    : IPipelineBehavior<TRequest>
    where TRequest : IRequest
{
    /// <inheritdoc />
    public async Task Handle(
        TRequest request,
        RequestHandlerDelegate next,
        CancellationToken cancellationToken)
    {
        long startTimestamp = Stopwatch.GetTimestamp();

        try
        {
            await next();
        }
        finally
        {
            TimeSpan elapsed = Stopwatch.GetElapsedTime(startTimestamp);

            Console.WriteLine(
                $"[PerformanceCounterBehavior] {typeof(TRequest).Name} took {elapsed.TotalMilliseconds:F3} ms.");
        }
    }
}