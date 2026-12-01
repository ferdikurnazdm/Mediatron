namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents a discovered request and its associated response type.
/// </summary>
internal sealed class RequestModel : IEquatable<RequestModel>
{
    public string RequestType { get; }

    public string ResponseType { get; }

    public RequestModel(string requestType, string responseType)
    {
        RequestType = requestType;
        ResponseType = responseType;
    }

    public bool Equals(RequestModel? other)
    {
        return other is not null &&
               string.Equals(RequestType, other.RequestType, StringComparison.Ordinal) &&
               string.Equals(ResponseType, other.ResponseType, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
        => obj is RequestModel other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            return (StringComparer.Ordinal.GetHashCode(RequestType) * 397)
                   ^ StringComparer.Ordinal.GetHashCode(ResponseType);
        }
    }
}
