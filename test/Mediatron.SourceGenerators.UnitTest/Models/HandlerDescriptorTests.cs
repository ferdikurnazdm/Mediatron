using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class RequestHandlerDescriptorTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        const string serviceType =
            "global::Mediatron.IRequestHandler<CreateProductCommand, int>";

        const string implementationType =
            "global::Application.CreateProductCommandHandler";

        const string serviceIdentity =
            "CreateProductHandlerIdentity";

        // Act
        RequestHandlerDescriptor descriptor = new(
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
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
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
        RequestHandlerDescriptor first = new(
            "FirstService",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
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
        RequestHandlerDescriptor first = new(
            "Service",
            "FirstHandler",
            "Identity");

        RequestHandlerDescriptor second = new(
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
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "FirstIdentity");

        RequestHandlerDescriptor second = new(
            "Service",
            "Handler",
            "SecondIdentity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenOtherDescriptorIsNull_ReturnsFalse()
    {
        // Arrange
        RequestHandlerDescriptor descriptor = new(
            "Service",
            "Handler",
            "Identity");

        // Act
        bool result = descriptor.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestHandlerDescriptor descriptor = new(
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
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        RequestHandlerDescriptor descriptor = new(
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
    public void Equals_WhenServiceTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
            "service",
            "Handler",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenImplementationTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
            "Service",
            "handler",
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
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
            "Service",
            "Handler",
            "identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenDescriptorsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestHandlerDescriptor first = new(
            "Service",
            "Handler",
            "Identity");

        RequestHandlerDescriptor second = new(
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
        RequestHandlerDescriptor descriptor = new(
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
