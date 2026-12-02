
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed class NotificationHandlerBinderGroupTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        ImmutableArray<NotificationHandlerDescriptor> handlers =
            ImmutableArray.Create(CreateHandler());

        // Act
        NotificationHandlerBinderGroup group = new(notification, handlers);

        // Assert
        _ = group.Notification.Should().BeSameAs(notification);
        _ = group.Handlers.Should().Equal(handlers);
    }

    [Fact]
    public void Constructor_WhenHandlersAreEmpty_PreservesEmptyArray()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        ImmutableArray<NotificationHandlerDescriptor> handlers =
            ImmutableArray<NotificationHandlerDescriptor>.Empty;

        // Act
        NotificationHandlerBinderGroup group = new(notification, handlers);

        // Assert
        _ = group.Handlers.Should().BeEmpty();
        _ = group.Handlers.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void Constructor_WhenHandlersAreDefault_NormalizesToEmptyArray()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        ImmutableArray<NotificationHandlerDescriptor> handlers = default;

        // Act
        NotificationHandlerBinderGroup group = new(notification, handlers);

        // Assert
        _ = group.Handlers.IsDefault.Should().BeFalse();
        _ = group.Handlers.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WhenMultipleHandlersAreProvided_PreservesHandlerOrder()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerDescriptor first = CreateHandler("FirstHandler");
        NotificationHandlerDescriptor second = CreateHandler("SecondHandler");

        ImmutableArray<NotificationHandlerDescriptor> handlers =
            ImmutableArray.Create(second, first);

        // Act
        NotificationHandlerBinderGroup group = new(notification, handlers);

        // Assert
        _ = group.Handlers.Should().Equal(second, first);
    }

    [Fact]
    public void Equals_WhenGroupsAreIdentical_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerBinderGroup first = CreateGroup();
        NotificationHandlerBinderGroup second = CreateGroup();

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenNotificationsAreDifferent_ReturnsFalse()
    {
        // Arrange
        ImmutableArray<NotificationHandlerDescriptor> handlers =
            ImmutableArray.Create(CreateHandler());

        NotificationHandlerBinderGroup first = new(
            CreateNotification("FirstNotification"),
            handlers);

        NotificationHandlerBinderGroup second = new(
            CreateNotification("SecondNotification"),
            handlers);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        ImmutableArray<NotificationHandlerDescriptor> handlers =
            ImmutableArray.Create(CreateHandler());

        NotificationHandlerBinderGroup first = new(
            CreateNotification(serviceIdentity: "FirstIdentity"),
            handlers);

        NotificationHandlerBinderGroup second = new(
            CreateNotification(serviceIdentity: "SecondIdentity"),
            handlers);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenHandlerImplementationsAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerBinderGroup first = new(
            notification,
            ImmutableArray.Create(CreateHandler("FirstHandler")));

        NotificationHandlerBinderGroup second = new(
            notification,
            ImmutableArray.Create(CreateHandler("SecondHandler")));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenHandlerCountsAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerBinderGroup first = new(
            notification,
            ImmutableArray.Create(CreateHandler()));

        NotificationHandlerBinderGroup second = new(
            notification,
            ImmutableArray.Create(
                CreateHandler(),
                CreateHandler("SecondHandler")));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenHandlerOrderIsDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerDescriptor firstHandler = CreateHandler("FirstHandler");
        NotificationHandlerDescriptor secondHandler = CreateHandler("SecondHandler");

        NotificationHandlerBinderGroup first = new(
            notification,
            ImmutableArray.Create(firstHandler, secondHandler));

        NotificationHandlerBinderGroup second = new(
            notification,
            ImmutableArray.Create(secondHandler, firstHandler));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenBothGroupsHaveNoHandlers_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerBinderGroup first = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenDefaultAndEmptyHandlerArraysAreCompared_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerBinderGroup first = new(
            CreateNotification(),
            default);

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOnlyOneGroupHasHandlers_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerBinderGroup first = CreateGroup();

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerBinderGroup group = CreateGroup();

        // Act
        bool result = group.Equals(group);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherGroupIsNull_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerBinderGroup group = CreateGroup();

        // Act
        bool result = group.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerBinderGroup group = CreateGroup();

        object other = CreateGroup();

        // Act
        bool result = group.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerBinderGroup group = CreateGroup();

        object other = new();

        // Act
        bool result = group.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenGroupsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerBinderGroup first = CreateGroup();
        NotificationHandlerBinderGroup second = CreateGroup();

        // Act
        int firstHashCode = first.GetHashCode();
        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenGroupsContainMultipleEquivalentHandlers_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerBinderGroup first = new(
            CreateNotification(),
            ImmutableArray.Create(
                CreateHandler("FirstHandler"),
                CreateHandler("SecondHandler")));

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray.Create(
                CreateHandler("FirstHandler"),
                CreateHandler("SecondHandler")));

        // Act
        int firstHashCode = first.GetHashCode();
        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenGroupsHaveNoHandlers_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerBinderGroup first = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

        // Act
        int firstHashCode = first.GetHashCode();
        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenDefaultAndEmptyHandlerArraysAreCompared_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerBinderGroup first = new(
            CreateNotification(),
            default);

        NotificationHandlerBinderGroup second = new(
            CreateNotification(),
            ImmutableArray<NotificationHandlerDescriptor>.Empty);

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
        NotificationHandlerBinderGroup group = CreateGroup();

        // Act
        int firstHashCode = group.GetHashCode();
        int secondHashCode = group.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static NotificationDescriptor CreateNotification(
        string notificationType = "Notification",
        string serviceIdentity = "Identity")
    {
        return new NotificationDescriptor(
            notificationType,
            serviceIdentity);
    }

    private static NotificationHandlerDescriptor CreateHandler(
        string implementationType = "Handler")
    {
        return new NotificationHandlerDescriptor(
            "Service",
            implementationType,
            "Identity");
    }

    private static NotificationHandlerBinderGroup CreateGroup()
    {
        return new NotificationHandlerBinderGroup(
            CreateNotification(),
            ImmutableArray.Create(CreateHandler()));
    }
}
