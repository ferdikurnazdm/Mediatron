using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class NotificationHandlerDescriptorTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        const string serviceType =
            "global::Mediatron.INotificationHandler<ProductCreatedEvent>";

        const string implementationType =
            "global::Application.ProductCreatedEventHandler";

        const string serviceIdentity =
            "ProductCreatedEventHandlerIdentity";

        // Act
        NotificationHandlerDescriptor descriptor = new(
            serviceType,
            implementationType,
            serviceIdentity);

        // Assert
        _ = descriptor.ServiceType.Should().Be(serviceType);

        _ = descriptor.ImplementationType.Should().Be(implementationType);

        _ = descriptor.ServiceIdentity.Should().Be(serviceIdentity);
    }

    [Fact]
    public void Equals_WhenDescriptorsAreIdentical_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        NotificationHandlerDescriptor second = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenServiceTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "FirstService",
            "Handler",
            "Identity");

        NotificationHandlerDescriptor second = new(
            "SecondService",
            "Handler",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenImplementationTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "Service",
            "FirstHandler",
            "Identity");

        NotificationHandlerDescriptor second = new(
            "Service",
            "SecondHandler",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "Service",
            "Handler",
            "FirstIdentity");

        NotificationHandlerDescriptor second = new(
            "Service",
            "Handler",
            "SecondIdentity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Theory]
    [InlineData("service", "Handler", "Identity")]
    [InlineData("Service", "handler", "Identity")]
    [InlineData("Service", "Handler", "identity")]
    public void Equals_WhenPropertyValuesDifferOnlyByCase_ReturnsFalse(
        string serviceType,
        string implementationType,
        string serviceIdentity)
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        NotificationHandlerDescriptor second = new(
            serviceType,
            implementationType,
            serviceIdentity);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenOtherDescriptorIsNull_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = descriptor.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = descriptor.Equals(descriptor);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        object other = new NotificationHandlerDescriptor(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        object other = new();

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithRequestHandlerDescriptor_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        object other = new RequestHandlerDescriptor(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenDescriptorsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        NotificationHandlerDescriptor second = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenCalledMultipleTimes_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        int firstHashCode = descriptor.GetHashCode();

        int secondHashCode = descriptor.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
