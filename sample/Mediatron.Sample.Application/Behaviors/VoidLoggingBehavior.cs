using System;
using System.Diagnostics;

namespace Mediatron.Sample.Application.Behaviors;

public class VoidLoggingBehavior<TRequest> : IPipelineBehavior<TRequest> 
    where TRequest : IRequest
{
    public async Task Handle(TRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        Console.WriteLine($"[LoggingBehavior] (Void Request) Started: {requestName}");

        var stopwatch = Stopwatch.StartNew();

        await next();

        stopwatch.Stop();

        Console.WriteLine($"[LoggingBehavior] (Void Request) Finished: {requestName} in {stopwatch.ElapsedMilliseconds}ms");
    }
}