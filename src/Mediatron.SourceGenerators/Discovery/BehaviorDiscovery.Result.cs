
using System.Collections.Immutable;

using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.Discovery;

/// <summary>
/// Represents the result of discovering pipeline behaviors.
/// </summary>
internal sealed class BehaviorDiscoveryResult : IEquatable<BehaviorDiscoveryResult>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BehaviorDiscoveryResult"/> class.
    /// </summary>
    /// <param name="behaviors">The discovered pipeline behavior descriptors.</param>
    /// <param name="diagnostics">The diagnostics produced during discovery.</param>
    public BehaviorDiscoveryResult(
        ImmutableArray<BehaviorDescriptor> behaviors,
        ImmutableArray<Diagnostic> diagnostics)
    {
        Behaviors = behaviors.IsDefault
            ? ImmutableArray<BehaviorDescriptor>.Empty
            : behaviors;

        Diagnostics = diagnostics.IsDefault
            ? ImmutableArray<Diagnostic>.Empty
            : diagnostics;
    }

    /// <summary>
    /// Gets the discovered pipeline behavior descriptors.
    /// </summary>
    public ImmutableArray<BehaviorDescriptor> Behaviors { get; }

    /// <summary>
    /// Gets the diagnostics produced during pipeline behavior discovery.
    /// </summary>
    public ImmutableArray<Diagnostic> Diagnostics { get; }

    /// <inheritdoc />
    public bool Equals(BehaviorDiscoveryResult? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return Behaviors.SequenceEqual(other.Behaviors)
            && Diagnostics.SequenceEqual(other.Diagnostics);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is BehaviorDiscoveryResult other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            int hashCode = 17;

            foreach (BehaviorDescriptor behavior in Behaviors)
            {
                hashCode = (hashCode * 397) ^ behavior.GetHashCode();
            }

            foreach (Diagnostic diagnostic in Diagnostics)
            {
                hashCode = (hashCode * 397) ^ diagnostic.GetHashCode();
            }

            return hashCode;
        }
    }
}
