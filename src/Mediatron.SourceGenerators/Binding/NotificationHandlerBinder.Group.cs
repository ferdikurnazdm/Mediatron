
using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.Binding;

/// <summary>
/// Represents a notification and its associated handlers.
/// </summary>
internal sealed class NotificationHandlerBinderGroup
    : IEquatable<NotificationHandlerBinderGroup>
{
    public NotificationDescriptor Notification { get; }

    public ImmutableArray<NotificationHandlerDescriptor> Handlers { get; }

    public NotificationHandlerBinderGroup(
        NotificationDescriptor notification,
        ImmutableArray<NotificationHandlerDescriptor> handlers)
    {
        Notification = notification;

        Handlers = handlers.IsDefault
            ? ImmutableArray<NotificationHandlerDescriptor>.Empty
            : handlers;
    }

    public bool Equals(NotificationHandlerBinderGroup? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return Notification.Equals(other.Notification) &&
               Handlers.SequenceEqual(other.Handlers);
    }

    public override bool Equals(object? obj) =>
        obj is NotificationHandlerBinderGroup other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int hashCode = Notification.GetHashCode();

            foreach (NotificationHandlerDescriptor handler in Handlers)
            {
                hashCode = (hashCode * 397) ^ handler.GetHashCode();
            }

            return hashCode;
        }
    }
}
