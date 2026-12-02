using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Binding;

/// <summary>
/// Represents the result of matching a request with its handler.
/// </summary>
internal sealed class RequestHandlerBinderResult
    : IEquatable<RequestHandlerBinderResult>
{
    public RequestHandlerBinderPair? Pair { get; }

    public Diagnostic? Diagnostic { get; }

    private RequestHandlerBinderResult(
        RequestHandlerBinderPair? pair,
        Diagnostic? diagnostic)
    {
        Pair = pair;
        Diagnostic = diagnostic;
    }

    public static RequestHandlerBinderResult Success(RequestHandlerBinderPair pair)
        => new(pair, null);

    public static RequestHandlerBinderResult Failure(Diagnostic diagnostic)
        => new(null, diagnostic);

    public bool Equals(RequestHandlerBinderResult? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return Equals(Pair, other.Pair) &&
               Equals(Diagnostic, other.Diagnostic);
    }

    public override bool Equals(object? obj)
        => obj is RequestHandlerBinderResult other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int pairHashCode = Pair?.GetHashCode() ?? 0;

            int diagnosticHashCode = Diagnostic?.GetHashCode() ?? 0;

            return (pairHashCode * 397) ^ diagnosticHashCode;
        }
    }
}
