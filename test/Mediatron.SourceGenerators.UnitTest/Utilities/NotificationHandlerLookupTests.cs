using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed partial class NotificationHandlerLookupTests
{
    [Fact]
    public void GetHandlers_WhenLookupIsEmpty_ReturnsEmptyArray()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            Array.Empty<NotificationHandlerDescriptor>());

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().BeEmpty();

        _ = result.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void GetHandlers_WhenIdentityDoesNotExist_ReturnsEmptyArray()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("MissingIdentity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenSingleHandlerMatches_ReturnsHandler()
    {
        // Arrange
        NotificationHandlerDescriptor handler = CreateHandler();

        NotificationHandlerLookup lookup = new(
            new[] { handler });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()

            .Which.Should().BeSameAs(handler);
    }

    [Fact]
    public void GetHandlers_WhenMultipleHandlersMatch_ReturnsAllMatchingHandlers()
    {
        // Arrange
        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor third =
            CreateHandler("ThirdHandler");

        NotificationHandlerLookup lookup = new(
            new[] { first, second, third });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second, third);
    }

    [Fact]
    public void GetHandlers_WhenHandlersHaveDifferentIdentities_ReturnsOnlyMatchingHandlers()
    {
        // Arrange
        NotificationHandlerDescriptor first = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        NotificationHandlerDescriptor second = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        NotificationHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("FirstIdentity");

        // Assert
        _ = result.Should().ContainSingle()

            .Which.Should().BeSameAs(first);
    }

    [Fact]
    public void GetHandlers_WhenEquivalentHandlersAreDuplicated_ReturnsSingleHandler()
    {
        // Arrange
        NotificationHandlerDescriptor first = CreateHandler();

        NotificationHandlerDescriptor second = CreateHandler();

        NotificationHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHasDifferentServiceDisplays_ReturnsSingleHandler()
    {
        // Arrange
        NotificationHandlerDescriptor first = CreateHandler(
            serviceType: "ServiceA");

        NotificationHandlerDescriptor second = CreateHandler(
            serviceType: "ServiceB");

        NotificationHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenServiceDisplaysAreDifferent_SelectsHandlerDeterministically()
    {
        // Arrange
        NotificationHandlerDescriptor first = CreateHandler(
            serviceType: "ServiceB");

        NotificationHandlerDescriptor second = CreateHandler(
            serviceType: "ServiceA");

        NotificationHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(second);
    }

    [Fact]
    public void GetHandlers_WhenHandlersAreUnordered_ReturnsHandlersOrderedByImplementationType()
    {
        // Arrange
        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor third =
            CreateHandler("ThirdHandler");

        NotificationHandlerLookup lookup = new(
            new[] { third, first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second, third);
    }

    [Fact]
    public void GetHandlers_WhenIdentityDiffersOnlyByCase_ReturnsEmptyArray()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("identity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenImplementationTypesDifferOnlyByCase_ReturnsBothHandlers()
    {
        // Arrange
        NotificationHandlerDescriptor first =
            CreateHandler("Handler");

        NotificationHandlerDescriptor second =
            CreateHandler("handler");

        NotificationHandlerLookup lookup = new(
            new[] { second, first });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHandlesDifferentNotifications_ReturnsHandlerForEachIdentity()
    {
        // Arrange
        NotificationHandlerDescriptor first = CreateHandler(
            "SharedHandler",
            "FirstIdentity",
            "FirstService");

        NotificationHandlerDescriptor second = CreateHandler(
            "SharedHandler",
            "SecondIdentity",
            "SecondService");

        NotificationHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> firstResult =
            lookup.GetHandlers("FirstIdentity");

        ImmutableArray<NotificationHandlerDescriptor> secondResult =
            lookup.GetHandlers("SecondIdentity");

        // Assert
        _ = firstResult.Should().ContainSingle()
            .Which.Should().BeSameAs(first);

        _ = secondResult.Should().ContainSingle()
            .Which.Should().BeSameAs(second);
    }

    [Fact]
    public void GetHandlers_WhenMatchingAndUnrelatedHandlersExist_ReturnsAllMatchingHandlers()
    {
        // Arrange
        NotificationHandlerDescriptor first =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor second =
            CreateHandler("SecondHandler");

        NotificationHandlerDescriptor unrelated = CreateHandler(
            "UnrelatedHandler",
            "UnrelatedIdentity");

        NotificationHandlerLookup lookup = new(
            new[]
        {
            unrelated,
            second,
            first
        });

        // Act
        ImmutableArray<NotificationHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void Equals_WhenLookupsAreEmpty_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            Array.Empty<NotificationHandlerDescriptor>());

        NotificationHandlerLookup second = new(
            Array.Empty<NotificationHandlerDescriptor>());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenLookupsContainEquivalentHandlers_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            new[] { CreateHandler() });

        NotificationHandlerLookup second = new(
            new[] { CreateHandler() });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenHandlerOrderIsDifferent_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerDescriptor firstHandler =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor secondHandler =
            CreateHandler("SecondHandler");

        NotificationHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        NotificationHandlerLookup second = new(
            new[] { secondHandler, firstHandler });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenIdentityGroupOrderIsDifferent_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerDescriptor firstHandler = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        NotificationHandlerDescriptor secondHandler = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        NotificationHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        NotificationHandlerLookup second = new(
            new[] { secondHandler, firstHandler });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOneLookupContainsDuplicateHandlers_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            new[] { CreateHandler() });

        NotificationHandlerLookup second = new(
            new[]
        {
            CreateHandler(),
            CreateHandler()
        });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenImplementationTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            new[] { CreateHandler("FirstHandler") });

        NotificationHandlerLookup second = new(
            new[] { CreateHandler("SecondHandler") });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup first = new(new[]
        {
            CreateHandler(serviceIdentity: "FirstIdentity")
        });

        NotificationHandlerLookup second = new(new[]
        {
            CreateHandler(serviceIdentity: "SecondIdentity")
        });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup first = new(new[]
        {
            CreateHandler(serviceType: "FirstService")
        });

        NotificationHandlerLookup second = new(new[]
        {
            CreateHandler(serviceType: "SecondService")
        });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenHandlerCountsAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            new[] { CreateHandler() });

        NotificationHandlerLookup second = new(
            new[]
        {
            CreateHandler(),
            CreateHandler("SecondHandler")
        });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(lookup);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherLookupIsNull_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        object other = new NotificationHandlerLookup(
            new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        object other = new();

        // Act
        bool result = lookup.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenLookupsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            new[] { CreateHandler() });

        NotificationHandlerLookup second = new(
            new[] { CreateHandler() });

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenHandlerOrderIsDifferent_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerDescriptor firstHandler =
            CreateHandler("FirstHandler");

        NotificationHandlerDescriptor secondHandler =
            CreateHandler("SecondHandler");

        NotificationHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        NotificationHandlerLookup second = new(
            new[] { secondHandler, firstHandler });

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenLookupsAreEmpty_ReturnsSameHashCode()
    {
        // Arrange
        NotificationHandlerLookup first = new(
            Array.Empty<NotificationHandlerDescriptor>());

        NotificationHandlerLookup second = new(
            Array.Empty<NotificationHandlerDescriptor>());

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
        NotificationHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        int firstHashCode = lookup.GetHashCode();

        int secondHashCode = lookup.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }


}
