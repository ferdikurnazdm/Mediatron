using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Represents the result of discovering a notification.
/// </summary>
internal sealed class NotificationDiscoveryResult : IEquatable<NotificationDiscoveryResult>
{
    public NotificationDescriptor? Notification { get; }

    public Diagnostic? Diagnostic { get; }

    private NotificationDiscoveryResult(
        NotificationDescriptor? notification,
        Diagnostic? diagnostic)
    {
        Notification = notification;
        Diagnostic = diagnostic;
    }

    public static NotificationDiscoveryResult Success(NotificationDescriptor notification) => new(notification, null);

    public static NotificationDiscoveryResult Failure(Diagnostic diagnostic) => new(null, diagnostic);

    public bool Equals(NotificationDiscoveryResult? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return Equals(Notification, other.Notification) &&
               Equals(Diagnostic, other.Diagnostic);
    }

    public override bool Equals(object? obj) =>
        obj is NotificationDiscoveryResult other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int notificationHashCode = Notification?.GetHashCode() ?? 0;

            int diagnosticHashCode = Diagnostic?.GetHashCode() ?? 0;

            return (notificationHashCode * 397) ^ diagnosticHashCode;
        }
    }
}