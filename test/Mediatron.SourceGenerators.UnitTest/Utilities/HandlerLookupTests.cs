using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed class HandlerLookupTests
{
    [Fact]
    public void GetHandlers_WhenLookupIsEmpty_ReturnsEmptyArray()
    {
        // Arrange
        HandlerLookup lookup = new(Array.Empty<HandlerDescriptor>());

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenIdentityDoesNotExist_ReturnsEmptyArray()
    {
        // Arrange
        HandlerDescriptor handler = CreateHandler();

        HandlerLookup lookup = new(new[] { handler });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("MissingIdentity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenSingleHandlerMatches_ReturnsHandler()
    {
        // Arrange
        HandlerDescriptor handler = CreateHandler();

        HandlerLookup lookup = new(new[] { handler });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(handler);
    }

    [Fact]
    public void GetHandlers_WhenMultipleHandlersMatch_ReturnsAllMatchingHandlers()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler("FirstHandler");
        HandlerDescriptor second = CreateHandler("SecondHandler");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void GetHandlers_WhenHandlersHaveDifferentIdentities_ReturnsOnlyMatchingHandlers()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        HandlerDescriptor second = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("FirstIdentity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(first);
    }

    [Fact]
    public void GetHandlers_WhenEquivalentHandlersAreDuplicated_ReturnsSingleHandler()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler();
        HandlerDescriptor second = CreateHandler();

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHasDifferentServiceDisplays_ReturnsSingleHandler()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler(
            serviceType: "Service<string>");

        HandlerDescriptor second = CreateHandler(
            serviceType: "Service<string?>");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenServiceDisplaysAreDifferent_SelectsHandlerDeterministically()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler(
            serviceType: "ServiceB");

        HandlerDescriptor second = CreateHandler(
            serviceType: "ServiceA");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(second);
    }

    [Fact]
    public void GetHandlers_WhenHandlersAreUnordered_ReturnsHandlersOrderedByImplementationType()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler("FirstHandler");
        HandlerDescriptor second = CreateHandler("SecondHandler");
        HandlerDescriptor third = CreateHandler("ThirdHandler");

        HandlerLookup lookup = new(new[] { third, first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second, third);
    }

    [Fact]
    public void GetHandlers_WhenIdentityDiffersOnlyByCase_ReturnsEmptyArray()
    {
        // Arrange
        HandlerDescriptor handler = CreateHandler();

        HandlerLookup lookup = new(new[] { handler });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("identity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenImplementationTypesDifferOnlyByCase_ReturnsBothHandlers()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler("Handler");
        HandlerDescriptor second = CreateHandler("handler");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> result = lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHandlesDifferentRequests_ReturnsHandlerForEachIdentity()
    {
        // Arrange
        HandlerDescriptor first = CreateHandler(
            "Handler",
            "FirstIdentity",
            "FirstService");

        HandlerDescriptor second = CreateHandler(
            "Handler",
            "SecondIdentity",
            "SecondService");

        HandlerLookup lookup = new(new[] { first, second });

        // Act
        ImmutableArray<HandlerDescriptor> firstResult = lookup.GetHandlers("FirstIdentity");
        ImmutableArray<HandlerDescriptor> secondResult = lookup.GetHandlers("SecondIdentity");

        // Assert
        _ = firstResult.Should().ContainSingle()
            .Which.Should().BeSameAs(first);

        _ = secondResult.Should().ContainSingle()
            .Which.Should().BeSameAs(second);
    }

    [Fact]
    public void Equals_WhenLookupsAreEmpty_ReturnsTrue()
    {
        // Arrange
        HandlerLookup first = new(Array.Empty<HandlerDescriptor>());
        HandlerLookup second = new(Array.Empty<HandlerDescriptor>());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenLookupsContainEquivalentHandlers_ReturnsTrue()
    {
        // Arrange
        HandlerLookup first = new(new[] { CreateHandler() });
        HandlerLookup second = new(new[] { CreateHandler() });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenHandlerOrderIsDifferent_ReturnsTrue()
    {
        // Arrange
        HandlerDescriptor firstHandler = CreateHandler("FirstHandler");
        HandlerDescriptor secondHandler = CreateHandler("SecondHandler");

        HandlerLookup first = new(new[] { firstHandler, secondHandler });
        HandlerLookup second = new(new[] { secondHandler, firstHandler });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenIdentityGroupOrderIsDifferent_ReturnsTrue()
    {
        // Arrange
        HandlerDescriptor firstHandler = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        HandlerDescriptor secondHandler = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        HandlerLookup first = new(new[] { firstHandler, secondHandler });
        HandlerLookup second = new(new[] { secondHandler, firstHandler });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOneLookupContainsDuplicateHandlers_ReturnsTrue()
    {
        // Arrange
        HandlerLookup first = new(new[] { CreateHandler() });

        HandlerLookup second = new(new[]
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
        HandlerLookup first = new(new[] { CreateHandler("FirstHandler") });
        HandlerLookup second = new(new[] { CreateHandler("SecondHandler") });

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        HandlerLookup first = new(new[]
        {
            CreateHandler(serviceIdentity: "FirstIdentity")
        });

        HandlerLookup second = new(new[]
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
        HandlerLookup first = new(new[]
        {
            CreateHandler(serviceType: "FirstService")
        });

        HandlerLookup second = new(new[]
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
        HandlerLookup first = new(new[] { CreateHandler() });

        HandlerLookup second = new(new[]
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
        HandlerLookup lookup = new(new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(lookup);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherLookupIsNull_ReturnsFalse()
    {
        // Arrange
        HandlerLookup lookup = new(new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        HandlerLookup lookup = new(new[] { CreateHandler() });

        object other = new HandlerLookup(new[] { CreateHandler() });

        // Act
        bool result = lookup.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        HandlerLookup lookup = new(new[] { CreateHandler() });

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
        HandlerLookup first = new(new[] { CreateHandler() });
        HandlerLookup second = new(new[] { CreateHandler() });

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
        HandlerDescriptor firstHandler = CreateHandler("FirstHandler");
        HandlerDescriptor secondHandler = CreateHandler("SecondHandler");

        HandlerLookup first = new(new[] { firstHandler, secondHandler });
        HandlerLookup second = new(new[] { secondHandler, firstHandler });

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
        HandlerLookup lookup = new(new[] { CreateHandler() });

        // Act
        int firstHashCode = lookup.GetHashCode();
        int secondHashCode = lookup.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static HandlerDescriptor CreateHandler(
        string implementationType = "Handler",
        string serviceIdentity = "Identity",
        string serviceType = "Service")
    {
        return new HandlerDescriptor(
            serviceType,
            implementationType,
            serviceIdentity);
    }
}
