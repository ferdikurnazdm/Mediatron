using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class NotificationHandlerBinderTests
{
    [Fact]
    public void Bind_WhenLookupIsEmpty_ReturnsGroupWithoutHandlers()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerLookup lookup = new(
            Array.Empty<NotificationHandlerDescriptor>());

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Notification.Should().BeSameAs(notification);

        _ = result.Handlers.Should().BeEmpty();

        _ = result.Handlers.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void Bind_WhenSingleHandlerMatches_ReturnsGroupWithHandler()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerDescriptor handler = CreateHandler();

        NotificationHandlerLookup lookup =
            new(new[] { handler });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Notification.Should().BeSameAs(notification);

        _ = result.Handlers.Should().ContainSingle()
            .Which.Should().BeSameAs(handler);
    }

    [Fact]
    public void Bind_WhenMultipleHandlersMatch_ReturnsGroupWithAllHandlers()
    {
        // Arrange
        NotificationDescriptor notification =
            CreateNotification();

        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor third =
            CreateHandler("ThirdHandler");

        NotificationHandlerLookup lookup =
            new(new[] { first, second, third });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(notification, lookup);

        // Assert
        _ = result.Notification.Should().BeSameAs(notification);

        _ = result.Handlers.Should().Equal(first, second, third);
    }

    [Fact]
    public void Bind_WhenNoHandlerHasMatchingIdentity_ReturnsGroupWithoutHandlers()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerDescriptor handler = CreateHandler(
            serviceIdentity: "DifferentIdentity");

        NotificationHandlerLookup lookup =
            new(new[] { handler });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Notification.Should().BeSameAs(notification);

        _ = result.Handlers.Should().BeEmpty();
    }

    [Fact]
    public void Bind_WhenMatchingAndUnrelatedHandlersExist_ReturnsOnlyMatchingHandlers()
    {
        // Arrange
        NotificationDescriptor notification =
            CreateNotification();

        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor unrelated = CreateHandler(
            "UnrelatedHandler",
            "UnrelatedIdentity");

        NotificationHandlerLookup lookup =
            new(new[]
        {
            first,
            unrelated,
            second
        });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Handlers.Should().Equal(first, second);
    }

    [Fact]
    public void Bind_WhenEquivalentHandlersAreDuplicated_ReturnsSingleHandler()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerDescriptor first = CreateHandler();

        NotificationHandlerDescriptor second = CreateHandler();

        NotificationHandlerLookup lookup =
            new(new[] { first, second });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Handlers.Should().ContainSingle();
    }

    [Fact]
    public void Bind_WhenHandlersAreUnordered_ReturnsHandlersInDeterministicOrder()
    {
        // Arrange
        NotificationDescriptor notification =
            CreateNotification();

        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor third =
            CreateHandler("ThirdHandler");

        NotificationHandlerLookup lookup =
            new(new[] { third, first, second });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Handlers.Should().Equal(first, second, third);
    }

    [Fact]
    public void Bind_WhenServiceIdentityDiffersOnlyByCase_ReturnsGroupWithoutHandlers()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification(
            serviceIdentity: "Identity");

        NotificationHandlerDescriptor handler = CreateHandler(
            serviceIdentity: "identity");

        NotificationHandlerLookup lookup =
            new(new[] { handler });

        // Act
        NotificationHandlerBinderGroup result =
            NotificationHandlerBinder.Bind(
                notification,
                lookup);

        // Assert
        _ = result.Handlers.Should().BeEmpty();
    }

    [Fact]
    public void Bind_WhenSameImplementationHandlesDifferentNotifications_ReturnsMatchingHandler()
    {
        // Arrange
        NotificationDescriptor firstNotification = CreateNotification(
            "FirstNotification",
            "FirstIdentity");

        NotificationDescriptor secondNotification = CreateNotification(
            "SecondNotification",
            "SecondIdentity");

        NotificationHandlerDescriptor firstHandler = CreateHandler(
            "SharedHandler",
            "FirstIdentity",
            "FirstService");

        NotificationHandlerDescriptor secondHandler = CreateHandler(
            "SharedHandler",
            "SecondIdentity",
            "SecondService");

        NotificationHandlerLookup lookup =
            new(new[] { firstHandler, secondHandler });

        // Act
        NotificationHandlerBinderGroup first =
            NotificationHandlerBinder.Bind(
                firstNotification,
                lookup);

        NotificationHandlerBinderGroup second =
            NotificationHandlerBinder.Bind(
                secondNotification,
                lookup);

        // Assert
        _ = first.Handlers.Should().ContainSingle()
            .Which.Should().BeSameAs(firstHandler);

        _ = second.Handlers.Should().ContainSingle()
            .Which.Should().BeSameAs(secondHandler);
    }

    [Fact]
    public void Bind_WhenInputsAreEquivalent_ReturnsEquivalentGroups()
    {
        // Arrange
        NotificationDescriptor firstNotification =
            CreateNotification();

        NotificationDescriptor secondNotification =
            CreateNotification();

        NotificationHandlerLookup firstLookup =
            new(new[] { CreateHandler() });

        NotificationHandlerLookup secondLookup =
            new(new[] { CreateHandler() });

        // Act
        NotificationHandlerBinderGroup first =
            NotificationHandlerBinder.Bind(
                firstNotification,
                firstLookup);

        NotificationHandlerBinderGroup second =
            NotificationHandlerBinder.Bind(
                secondNotification,
                secondLookup);

        // Assert
        _ = first.Equals(second).Should().BeTrue();

        _ = first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void Bind_WhenHandlerIsAdded_ReturnsDifferentGroup()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        NotificationHandlerLookup firstLookup =
            new(new[]
        {
            CreateHandler()
        });

        NotificationHandlerLookup secondLookup =
            new(new[]
        {
            CreateHandler(),
            CreateHandler("SecondHandler")
        });

        // Act
        NotificationHandlerBinderGroup first =
            NotificationHandlerBinder.Bind(
                notification,
                firstLookup);

        NotificationHandlerBinderGroup second =
            NotificationHandlerBinder.Bind(
                notification,
                secondLookup);

        // Assert
        _ = first.Equals(second).Should().BeFalse();

        _ = first.Handlers.Should().ContainSingle();

        _ = second.Handlers.Should().HaveCount(2);
    }

    [Fact]
    public void Bind_WhenHandlerIsRemoved_PreservesNotificationWithoutHandlers()
    {
        // Arrange
        NotificationDescriptor notification =
            CreateNotification();

        NotificationHandlerLookup firstLookup =
            new(new[] { CreateHandler() });

        NotificationHandlerLookup secondLookup =
            new(
            Array.Empty<NotificationHandlerDescriptor>());

        // Act
        NotificationHandlerBinderGroup first =
            NotificationHandlerBinder.Bind(
                notification,
                firstLookup);

        NotificationHandlerBinderGroup second =
            NotificationHandlerBinder.Bind(
                notification,
                secondLookup);

        // Assert
        _ = first.Handlers.Should().ContainSingle();

        _ = second.Handlers.Should().BeEmpty();

        _ = second.Notification.Should().BeSameAs(notification);

        _ = first.Equals(second).Should().BeFalse();
    }

    [Fact]
    public void Bind_WhenUnrelatedHandlerIsAdded_ReturnsEquivalentGroup()
    {
        // Arrange
        NotificationDescriptor notification =
            CreateNotification();

        NotificationHandlerDescriptor handler =
            CreateHandler();

        NotificationHandlerLookup firstLookup =
            new(new[] { handler });

        NotificationHandlerLookup secondLookup =
            new(new[]
        {
            handler,
            CreateHandler(
                "UnrelatedHandler",
                "UnrelatedIdentity")
        });

        // Act
        NotificationHandlerBinderGroup first =
            NotificationHandlerBinder.Bind(
                notification,
                firstLookup);

        NotificationHandlerBinderGroup second =
            NotificationHandlerBinder.Bind(
                notification,
                secondLookup);

        // Assert
        _ = first.Equals(second).Should().BeTrue();

        _ = first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
