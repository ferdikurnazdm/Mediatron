
using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.Utilities;

/// <summary>
/// Provides indexed access to notification handlers by their canonical service identities.
/// </summary>
internal sealed class NotificationHandlerLookup : IEquatable<NotificationHandlerLookup>
{
    private readonly ImmutableDictionary<string, ImmutableArray<NotificationHandlerDescriptor>> _handlers;
    private readonly ImmutableArray<NotificationHandlerDescriptor> _orderedHandlers;
    private readonly int _hashCode;

    public NotificationHandlerLookup(IEnumerable<NotificationHandlerDescriptor> handlers)
    {
        _handlers = handlers
            .GroupBy(handler => handler.ServiceIdentity, StringComparer.Ordinal)
            .ToImmutableDictionary(
                group => group.Key,
                CreateHandlerGroup,
                StringComparer.Ordinal);

        _orderedHandlers = _handlers
            .OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .SelectMany(entry => entry.Value)
            .ToImmutableArray();

        _hashCode = CalculateHashCode();
    }

    public ImmutableArray<NotificationHandlerDescriptor> GetHandlers(string serviceIdentity)
    {
        if (_handlers.TryGetValue(
            serviceIdentity,
            out ImmutableArray<NotificationHandlerDescriptor> handlers))
        {
            return handlers;
        }

        return ImmutableArray<NotificationHandlerDescriptor>.Empty;
    }

    public bool Equals(NotificationHandlerLookup? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null || _hashCode != other._hashCode)
        {
            return false;
        }

        return _orderedHandlers.SequenceEqual(other._orderedHandlers);
    }

    public override bool Equals(object? obj) =>
        obj is NotificationHandlerLookup other && Equals(other);

    public override int GetHashCode() => _hashCode;

    private int CalculateHashCode()
    {
        unchecked
        {
            int hashCode = 17;

            foreach (NotificationHandlerDescriptor handler in _orderedHandlers)
            {
                hashCode = (hashCode * 397) ^ handler.GetHashCode();
            }

            return hashCode;
        }
    }

    private static ImmutableArray<NotificationHandlerDescriptor> CreateHandlerGroup(
        IEnumerable<NotificationHandlerDescriptor> handlers)
    {
        return handlers
            .GroupBy(handler => handler.ImplementationType, StringComparer.Ordinal)
            .Select(group => group
                .OrderBy(handler => handler.ServiceType, StringComparer.Ordinal)
                .First())
            .OrderBy(handler => handler.ImplementationType, StringComparer.Ordinal)
            .ToImmutableArray();
    }
}
