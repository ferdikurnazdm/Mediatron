
namespace Mediatron.SourceGenerators.Models;

/// <summary>
/// Represents a discovered pipeline behavior and its dependency injection registration information.
/// </summary>
internal sealed class BehaviorDescriptor : IEquatable<BehaviorDescriptor>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BehaviorDescriptor"/> class.
    /// </summary>
    /// <param name="serviceType">The fully qualified pipeline behavior service type.</param>
    /// <param name="implementationType">The fully qualified pipeline behavior implementation type.</param>
    /// <param name="isOpenGeneric">Whether the pipeline behavior is an open generic type.</param>
    public BehaviorDescriptor(
        string serviceType,
        string implementationType,
        bool isOpenGeneric)
    {
        ServiceType = serviceType;
        ImplementationType = implementationType;
        IsOpenGeneric = isOpenGeneric;
    }

    /// <summary>
    /// Gets the fully qualified pipeline behavior service type.
    /// </summary>
    public string ServiceType { get; }

    /// <summary>
    /// Gets the fully qualified pipeline behavior implementation type.
    /// </summary>
    public string ImplementationType { get; }

    /// <summary>
    /// Gets a value indicating whether the pipeline behavior is an open generic type.
    /// </summary>
    public bool IsOpenGeneric { get; }

    /// <inheritdoc />
    public bool Equals(BehaviorDescriptor? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return string.Equals(ServiceType, other.ServiceType, StringComparison.Ordinal)
            && string.Equals(ImplementationType, other.ImplementationType, StringComparison.Ordinal)
            && IsOpenGeneric == other.IsOpenGeneric;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is BehaviorDescriptor other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            int hashCode = StringComparer.Ordinal.GetHashCode(ServiceType);

            hashCode = (hashCode * 397) ^ StringComparer.Ordinal.GetHashCode(ImplementationType);
            hashCode = (hashCode * 397) ^ IsOpenGeneric.GetHashCode();

            return hashCode;
        }
    }
}
