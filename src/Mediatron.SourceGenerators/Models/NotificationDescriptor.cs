namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents a discovered notification and its handler service identity.
/// </summary>
internal sealed class NotificationDescriptor : IEquatable<NotificationDescriptor>
{
    public string NotificationType { get; }

    public string ServiceIdentity { get; }

    public NotificationDescriptor(
        string notificationType,
        string serviceIdentity)
    {
        NotificationType = notificationType;
        ServiceIdentity = serviceIdentity;
    }

    public bool Equals(NotificationDescriptor? other)
    {
        return other is not null &&
               string.Equals(NotificationType, other.NotificationType, StringComparison.Ordinal) &&
               string.Equals(ServiceIdentity, other.ServiceIdentity, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
        => obj is NotificationDescriptor other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int notificationHashCode = StringComparer.Ordinal.GetHashCode(NotificationType);

            int serviceHashCode = StringComparer.Ordinal.GetHashCode(ServiceIdentity);

            return (notificationHashCode * 397) ^ serviceHashCode;
        }
    }
}