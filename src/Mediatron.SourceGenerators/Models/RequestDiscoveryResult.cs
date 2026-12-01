using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents the result of request discovery.
/// </summary>
internal sealed class RequestDiscoveryResult
{
    public RequestModel? Request { get; }

    public Diagnostic? Diagnostic { get; }

    private RequestDiscoveryResult(
        RequestModel? request,
        Diagnostic? diagnostic)
    {
        Request = request;
        Diagnostic = diagnostic;
    }

    public static RequestDiscoveryResult Success(RequestModel request)
        => new(request, null);

    public static RequestDiscoveryResult Failure(Diagnostic diagnostic)
        => new(null, diagnostic);
}
