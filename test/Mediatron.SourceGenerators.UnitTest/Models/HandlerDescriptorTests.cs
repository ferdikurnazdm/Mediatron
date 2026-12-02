using FluentAssertions;

using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class HandlerDescriptorTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        const string serviceType = "global::Mediatron.IRequestHandler<CreateProductCommand, int>";
        const string implementationType = "global::Application.CreateProductCommandHandler";
        const string serviceIdentity = "CreateProductHandlerIdentity";

        // Act
        HandlerDescriptor descriptor = new(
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
        HandlerDescriptor first = new("Service", "Handler", "Identity");
        HandlerDescriptor second = new("Service", "Handler", "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenServiceTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("FirstService", "Handler", "Identity");
        HandlerDescriptor second = new("SecondService", "Handler", "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenImplementationTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "FirstHandler", "Identity");
        HandlerDescriptor second = new("Service", "SecondHandler", "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "Handler", "FirstIdentity");
        HandlerDescriptor second = new("Service", "Handler", "SecondIdentity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenOtherDescriptorIsNull_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor descriptor = new("Service", "Handler", "Identity");

        // Act
        bool result = descriptor.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        HandlerDescriptor descriptor = new("Service", "Handler", "Identity");
        object other = new HandlerDescriptor("Service", "Handler", "Identity");

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor descriptor = new("Service", "Handler", "Identity");
        object other = new();

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "Handler", "Identity");
        HandlerDescriptor second = new("service", "Handler", "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenImplementationTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "Handler", "Identity");
        HandlerDescriptor second = new("Service", "handler", "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "Handler", "Identity");
        HandlerDescriptor second = new("Service", "Handler", "identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenDescriptorsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        HandlerDescriptor first = new("Service", "Handler", "Identity");
        HandlerDescriptor second = new("Service", "Handler", "Identity");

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
        HandlerDescriptor descriptor = new("Service", "Handler", "Identity");

        // Act
        int firstHashCode = descriptor.GetHashCode();
        int secondHashCode = descriptor.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
