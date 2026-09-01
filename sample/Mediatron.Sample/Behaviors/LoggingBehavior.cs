using System.Diagnostics;

using Microsoft.Extensions.Logging;

namespace Mediatron.Sample.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        string requestName = typeof(TRequest).Name;

        Console.WriteLine($"[LoggingBehavior] Starting request: {requestName}");

        var stopwatch = Stopwatch.StartNew();

        var response = await next();

        stopwatch.Stop();

        Console.WriteLine($"[LoggingBehavior] Finished request: {requestName} in {stopwatch.ElapsedMilliseconds}ms");

        return response;
    }
}