using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Represents the result of discovering a request and its source location.
/// </summary>
internal sealed class RequestDiscoveryResult : IEquatable<RequestDiscoveryResult>
{
    public RequestDescriptor? Request { get; }

    public Diagnostic? Diagnostic { get; }

    public Location Location { get; }

    private RequestDiscoveryResult(
        RequestDescriptor? request,
        Diagnostic? diagnostic,
        Location location)
    {
        Request = request;
        Diagnostic = diagnostic;
        Location = location;
    }

    public static RequestDiscoveryResult Success(
        RequestDescriptor request,
        Location location) => new(request, null, location);

    public static RequestDiscoveryResult Failure(Diagnostic diagnostic)
        => new(null, diagnostic, diagnostic.Location);

    public bool Equals(RequestDiscoveryResult? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return Equals(Request, other.Request) &&
               Equals(Diagnostic, other.Diagnostic) &&
               Location.Equals(other.Location);
    }

    public override bool Equals(object? obj)
        => obj is RequestDiscoveryResult other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int requestHashCode = Request?.GetHashCode() ?? 0;

            int diagnosticHashCode = Diagnostic?.GetHashCode() ?? 0;

            int hashCode = (requestHashCode * 397) ^ diagnosticHashCode;

            return (hashCode * 397) ^ Location.GetHashCode();
        }
    }
}
