using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed partial class BehaviorDescriptorTests
{
    [Fact]
    public void Constructor_WithClosedGenericBehavior_InitializesProperties()
    {
        // Arrange
        string serviceType = ClosedServiceType;

        string implementationType = ClosedImplementationType;

        // Act
        BehaviorDescriptor descriptor = new(
            serviceType,
            implementationType,
            false);

        // Assert
        _ = descriptor.ServiceType.Should().Be(serviceType);

        _ = descriptor.ImplementationType.Should().Be(implementationType);

        _ = descriptor.IsOpenGeneric.Should().BeFalse();
    }

    [Fact]
    public void Constructor_WithOpenGenericBehavior_InitializesProperties()
    {
        // Arrange
        string serviceType = OpenServiceType;

        string implementationType = OpenImplementationType;

        // Act
        BehaviorDescriptor descriptor = new(
            serviceType,
            implementationType,
            true);

        // Assert
        _ = descriptor.ServiceType.Should().Be(serviceType);

        _ = descriptor.ImplementationType.Should().Be(implementationType);

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithSameInstance_ReturnsTrue()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        // Act
        bool result = descriptor.Equals(descriptor);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        // Act
        bool result = descriptor.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Theory]
    [InlineData(ClosedServiceType, ClosedImplementationType, false)]
    [InlineData(OpenServiceType, OpenImplementationType, true)]
    public void Equals_WithIdenticalValues_ReturnsTrue(
        string serviceType,
        string implementationType,
        bool isOpenGeneric)
    {
        // Arrange
        BehaviorDescriptor first = new(
            serviceType,
            implementationType,
            isOpenGeneric);

        BehaviorDescriptor second = new(
            serviceType,
            implementationType,
            isOpenGeneric);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentServiceType_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor first = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor second = new(
            "global::Mediatron.IPipelineBehavior<global::Application.ProductDeleteCommand>",
            ClosedImplementationType,
            false);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentImplementationType_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor first = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor second = new(
            ClosedServiceType,
            "global::Application.ValidationBehavior",
            false);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentIsOpenGeneric_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor first = new(
            OpenServiceType,
            OpenImplementationType,
            true);

        BehaviorDescriptor second = new(
            OpenServiceType,
            OpenImplementationType,
            false);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentServiceTypeCasing_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor first = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor second = new(
            ClosedServiceType.ToLowerInvariant(),
            ClosedImplementationType,
            false);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentImplementationTypeCasing_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor first = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor second = new(
            ClosedServiceType,
            ClosedImplementationType.ToLowerInvariant(),
            false);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        object other = new BehaviorDescriptor(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);
        object other = new();

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNullObject_ReturnsFalse()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);
        object? other = null;

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Theory]
    [InlineData(ClosedServiceType, ClosedImplementationType, false)]
    [InlineData(OpenServiceType, OpenImplementationType, true)]
    public void GetHashCode_WithEquivalentDescriptors_ReturnsSameHashCode(
        string serviceType,
        string implementationType,
        bool isOpenGeneric)
    {
        // Arrange
        BehaviorDescriptor first = new(
            serviceType,
            implementationType,
            isOpenGeneric);

        BehaviorDescriptor second = new(
            serviceType,
            implementationType,
            isOpenGeneric);

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WithSameInstance_ReturnsConsistentHashCode()
    {
        // Arrange
        BehaviorDescriptor descriptor = new(
            OpenServiceType,
            OpenImplementationType,
            true);

        // Act
        int firstHashCode = descriptor.GetHashCode();

        int secondHashCode = descriptor.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void Distinct_WithEquivalentDescriptors_ReturnsUniqueDescriptors()
    {
        // Arrange
        BehaviorDescriptor first = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor second = new(
            ClosedServiceType,
            ClosedImplementationType,
            false);

        BehaviorDescriptor third = new(
            OpenServiceType,
            OpenImplementationType,
            true);

        BehaviorDescriptor[] descriptors = [first, second, third];

        // Act
        BehaviorDescriptor[] result = descriptors.Distinct().ToArray();

        // Assert
        _ = result.Should().HaveCount(2);

        _ = result.Should().Equal(first, third);
    }
}
