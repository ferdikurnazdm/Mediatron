using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class NotificationDescriptorTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        const string notificationType = "global::Application.ProductCreatedEvent";

        const string serviceIdentity = "ProductCreatedEventHandlerIdentity";

        // Act
        NotificationDescriptor descriptor = new(
            notificationType,
            serviceIdentity);

        // Assert
        _ = descriptor.NotificationType.Should().Be(notificationType);

        _ = descriptor.ServiceIdentity.Should().Be(serviceIdentity);
    }

    [Fact]
    public void Equals_WhenDescriptorsAreIdentical_ReturnsTrue()
    {
        // Arrange
        NotificationDescriptor first = new(
            "Notification",
            "Identity");

        NotificationDescriptor second = new(
            "Notification",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenNotificationTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor first = new(
            "FirstNotification",
            "Identity");

        NotificationDescriptor second = new(
            "SecondNotification",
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
        NotificationDescriptor first = new(
            "Notification",
            "FirstIdentity");

        NotificationDescriptor second = new(
            "Notification",
            "SecondIdentity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenNotificationTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor first = new(
            "Notification",
            "Identity");

        NotificationDescriptor second = new(
            "notification",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor first = new(
            "Notification",
            "Identity");

        NotificationDescriptor second = new(
            "Notification",
            "identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenOtherDescriptorIsNull_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor descriptor = new(
            "Notification",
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
        NotificationDescriptor descriptor = new(
            "Notification",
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
        NotificationDescriptor descriptor = new(
            "Notification",
            "Identity");

        object other = new NotificationDescriptor(
            "Notification",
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
        NotificationDescriptor descriptor = new(
            "Notification",
            "Identity");

        object other = new();

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenDescriptorsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        NotificationDescriptor first = new(
            "Notification",
            "Identity");

        NotificationDescriptor second = new(
            "Notification",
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
        NotificationDescriptor descriptor = new(
            "Notification",
            "Identity");

        // Act
        int firstHashCode = descriptor.GetHashCode();

        int secondHashCode = descriptor.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
