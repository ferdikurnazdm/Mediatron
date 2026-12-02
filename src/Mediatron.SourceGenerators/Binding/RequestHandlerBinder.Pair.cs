using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.Binding;

/// <summary>
/// Represents a validated request and its corresponding handler.
/// </summary>
internal sealed class RequestHandlerBinderPair
    : IEquatable<RequestHandlerBinderPair>
{
    public RequestDescriptor Request { get; }

    public RequestHandlerDescriptor Handler { get; }

    public RequestHandlerBinderPair(
        RequestDescriptor request,
        RequestHandlerDescriptor handler)
    {
        Request = request;
        Handler = handler;
    }

    public bool Equals(RequestHandlerBinderPair? other)
    {
        return other is not null &&
               Request.Equals(other.Request) &&
               Handler.Equals(other.Handler);
    }

    public override bool Equals(object? obj)
        => obj is RequestHandlerBinderPair other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            return (Request.GetHashCode() * 397) ^ Handler.GetHashCode();
        }
    }
}
