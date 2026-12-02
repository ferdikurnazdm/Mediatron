namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents a discovered notification handler and its service contract.
/// </summary>
internal sealed class NotificationHandlerDescriptor
    : IEquatable<NotificationHandlerDescriptor>
{
    public string ServiceType { get; }

    public string ImplementationType { get; }

    public string ServiceIdentity { get; }

    public NotificationHandlerDescriptor(
        string serviceType,
        string implementationType,
        string serviceIdentity)
    {
        ServiceType = serviceType;
        ImplementationType = implementationType;
        ServiceIdentity = serviceIdentity;
    }

    public bool Equals(NotificationHandlerDescriptor? other)
    {
        return other is not null &&
               string.Equals(ServiceType, other.ServiceType, StringComparison.Ordinal) &&
               string.Equals(ImplementationType, other.ImplementationType, StringComparison.Ordinal) &&
               string.Equals(ServiceIdentity, other.ServiceIdentity, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) =>
        obj is NotificationHandlerDescriptor other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int serviceHashCode = StringComparer.Ordinal.GetHashCode(ServiceType);

            int implementationHashCode = StringComparer.Ordinal.GetHashCode(ImplementationType);

            int identityHashCode = StringComparer.Ordinal.GetHashCode(ServiceIdentity);

            int hashCode = (serviceHashCode * 397) ^ implementationHashCode;

            return (hashCode * 397) ^ identityHashCode;
        }
    }
}