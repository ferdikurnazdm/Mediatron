using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.Utilities;

/// <summary>
/// Provides indexed access to request handlers by their canonical service identities.
/// </summary>
internal sealed class HandlerLookup : IEquatable<HandlerLookup>
{
    private readonly ImmutableDictionary<
        string,
        ImmutableArray<HandlerDescriptor>> _handlers;

    private readonly ImmutableArray<HandlerDescriptor> _orderedHandlers;

    private readonly int _hashCode;

    public HandlerLookup(IEnumerable<HandlerDescriptor> handlers)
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

    public ImmutableArray<HandlerDescriptor> GetHandlers(string serviceIdentity)
    {
        if (_handlers.TryGetValue(
            serviceIdentity,
            out ImmutableArray<HandlerDescriptor> handlers))
        {
            return handlers;
        }

        return ImmutableArray<HandlerDescriptor>.Empty;
    }

    public bool Equals(HandlerLookup? other)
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

    public override bool Equals(object? obj) => obj is HandlerLookup other && Equals(other);

    public override int GetHashCode() => _hashCode;

    private int CalculateHashCode()
    {
        unchecked
        {
            int hashCode = 17;

            foreach (HandlerDescriptor handler in _orderedHandlers)
            {
                hashCode = (hashCode * 397) ^ handler.GetHashCode();
            }

            return hashCode;
        }
    }

    private static ImmutableArray<HandlerDescriptor> CreateHandlerGroup(
        IEnumerable<HandlerDescriptor> handlers)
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
