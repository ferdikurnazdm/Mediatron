using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed partial class HandlerLookupTests
{
    [Fact]
    public void GetHandlers_WhenLookupIsEmpty_ReturnsEmptyArray()
    {
        // Arrange
        RequestHandlerLookup lookup = new(
            Array.Empty<RequestHandlerDescriptor>());

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenIdentityDoesNotExist_ReturnsEmptyArray()
    {
        // Arrange
        RequestHandlerDescriptor handler = CreateHandler();

        RequestHandlerLookup lookup = new(
            new[] { handler });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("MissingIdentity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenSingleHandlerMatches_ReturnsHandler()
    {
        // Arrange
        RequestHandlerDescriptor handler = CreateHandler();

        RequestHandlerLookup lookup = new(
            new[] { handler });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(handler);
    }

    [Fact]
    public void GetHandlers_WhenMultipleHandlersMatch_ReturnsAllMatchingHandlers()
    {
        // Arrange
        RequestHandlerDescriptor first =
            CreateHandler("FirstHandler");

        RequestHandlerDescriptor second =
            CreateHandler("SecondHandler");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void GetHandlers_WhenHandlersHaveDifferentIdentities_ReturnsOnlyMatchingHandlers()
    {
        // Arrange
        RequestHandlerDescriptor first = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        RequestHandlerDescriptor second = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("FirstIdentity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(first);
    }

    [Fact]
    public void GetHandlers_WhenEquivalentHandlersAreDuplicated_ReturnsSingleHandler()
    {
        // Arrange
        RequestHandlerDescriptor first = CreateHandler();

        RequestHandlerDescriptor second = CreateHandler();

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHasDifferentServiceDisplays_ReturnsSingleHandler()
    {
        // Arrange
        RequestHandlerDescriptor first = CreateHandler(
            serviceType: "Service<string>");

        RequestHandlerDescriptor second = CreateHandler(
            serviceType: "Service<string?>");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle();
    }

    [Fact]
    public void GetHandlers_WhenServiceDisplaysAreDifferent_SelectsHandlerDeterministically()
    {
        // Arrange
        RequestHandlerDescriptor first = CreateHandler(
            serviceType: "ServiceB");

        RequestHandlerDescriptor second = CreateHandler(
            serviceType: "ServiceA");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().ContainSingle()
            .Which.Should().BeSameAs(second);
    }

    [Fact]
    public void GetHandlers_WhenHandlersAreUnordered_ReturnsHandlersOrderedByImplementationType()
    {
        // Arrange
        RequestHandlerDescriptor first =
            CreateHandler("FirstHandler");

        RequestHandlerDescriptor second =
            CreateHandler("SecondHandler");

        RequestHandlerDescriptor third =
            CreateHandler("ThirdHandler");

        RequestHandlerLookup lookup = new(
            new[] { third, first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second, third);
    }

    [Fact]
    public void GetHandlers_WhenIdentityDiffersOnlyByCase_ReturnsEmptyArray()
    {
        // Arrange
        RequestHandlerDescriptor handler = CreateHandler();

        RequestHandlerLookup lookup = new(
            new[] { handler });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("identity");

        // Assert
        _ = result.Should().BeEmpty();
    }

    [Fact]
    public void GetHandlers_WhenImplementationTypesDifferOnlyByCase_ReturnsBothHandlers()
    {
        // Arrange
        RequestHandlerDescriptor first =
            CreateHandler("Handler");

        RequestHandlerDescriptor second =
            CreateHandler("handler");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> result =
            lookup.GetHandlers("Identity");

        // Assert
        _ = result.Should().Equal(first, second);
    }

    [Fact]
    public void GetHandlers_WhenSameImplementationHandlesDifferentRequests_ReturnsHandlerForEachIdentity()
    {
        // Arrange
        RequestHandlerDescriptor first = CreateHandler(
            "Handler",
            "FirstIdentity",
            "FirstService");

        RequestHandlerDescriptor second = CreateHandler(
            "Handler",
            "SecondIdentity",
            "SecondService");

        RequestHandlerLookup lookup = new(
            new[] { first, second });

        // Act
        ImmutableArray<RequestHandlerDescriptor> firstResult =
            lookup.GetHandlers("FirstIdentity");

        ImmutableArray<RequestHandlerDescriptor> secondResult =
            lookup.GetHandlers("SecondIdentity");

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
        RequestHandlerLookup first = new(
            Array.Empty<RequestHandlerDescriptor>());

        RequestHandlerLookup second = new(
            Array.Empty<RequestHandlerDescriptor>());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenLookupsContainEquivalentHandlers_ReturnsTrue()
    {
        // Arrange
        RequestHandlerLookup first = new(
            new[] { CreateHandler() });

        RequestHandlerLookup second = new(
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
        RequestHandlerDescriptor firstHandler =
            CreateHandler("FirstHandler");

        RequestHandlerDescriptor secondHandler =
            CreateHandler("SecondHandler");

        RequestHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        RequestHandlerLookup second = new(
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
        RequestHandlerDescriptor firstHandler = CreateHandler(
            "FirstHandler",
            "FirstIdentity");

        RequestHandlerDescriptor secondHandler = CreateHandler(
            "SecondHandler",
            "SecondIdentity");

        RequestHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        RequestHandlerLookup second = new(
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
        RequestHandlerLookup first = new(
            new[] { CreateHandler() });

        RequestHandlerLookup second = new(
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
        RequestHandlerLookup first = new(
            new[] { CreateHandler("FirstHandler") });

        RequestHandlerLookup second = new(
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
        RequestHandlerLookup first = new(new[]
        {
            CreateHandler(serviceIdentity: "FirstIdentity")
        });

        RequestHandlerLookup second = new(new[]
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
        RequestHandlerLookup first = new(new[]
        {
            CreateHandler(serviceType: "FirstService")
        });

        RequestHandlerLookup second = new(new[]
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
        RequestHandlerLookup first = new(
            new[] { CreateHandler() });

        RequestHandlerLookup second = new(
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
        RequestHandlerLookup lookup = new(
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
        RequestHandlerLookup lookup = new(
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
        RequestHandlerLookup lookup = new(
            new[] { CreateHandler() });

        object other = new RequestHandlerLookup(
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
        RequestHandlerLookup lookup = new(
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
        RequestHandlerLookup first = new(
            new[] { CreateHandler() });

        RequestHandlerLookup second = new(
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
        RequestHandlerDescriptor firstHandler =
            CreateHandler("FirstHandler");

        RequestHandlerDescriptor secondHandler =
            CreateHandler("SecondHandler");

        RequestHandlerLookup first = new(
            new[] { firstHandler, secondHandler });

        RequestHandlerLookup second = new(
            new[] { secondHandler, firstHandler });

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
        RequestHandlerLookup lookup = new(
            new[] { CreateHandler() });

        // Act
        int firstHashCode = lookup.GetHashCode();

        int secondHashCode = lookup.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
