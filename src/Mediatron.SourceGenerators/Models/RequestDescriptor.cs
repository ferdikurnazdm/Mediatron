namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents a request and its optional response type.
/// </summary>
internal sealed class RequestDescriptor : IEquatable<RequestDescriptor>
{
    public string RequestType { get; }

    public string? ResponseType { get; }

    public string ServiceIdentity { get; }

    public bool HasResponse => ResponseType is not null;

    public RequestDescriptor(
        string requestType,
        string? responseType,
        string serviceIdentity)
    {
        RequestType = requestType;
        ResponseType = responseType;
        ServiceIdentity = serviceIdentity;
    }

    public bool Equals(RequestDescriptor? other)
    {
        return other is not null &&
               string.Equals(RequestType, other.RequestType, StringComparison.Ordinal) &&
               string.Equals(ResponseType, other.ResponseType, StringComparison.Ordinal) &&
               string.Equals(ServiceIdentity, other.ServiceIdentity, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => obj is RequestDescriptor other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int requestHashCode = StringComparer.Ordinal.GetHashCode(RequestType);

            int responseHashCode = ResponseType is null
                ? 0
                : StringComparer.Ordinal.GetHashCode(ResponseType);

            int serviceHashCode = StringComparer.Ordinal.GetHashCode(ServiceIdentity);

            int hashCode = (requestHashCode * 397) ^ responseHashCode;

            return (hashCode * 397) ^ serviceHashCode;
        }
    }
}
