using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class RequestDescriptorTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        const string requestType =
            "global::Application.CreateProductCommand";

        const string responseType =
            "int";

        const string serviceIdentity =
            "CreateProductHandlerIdentity";

        // Act
        RequestDescriptor descriptor = new(
            requestType,
            responseType,
            serviceIdentity);

        // Assert
        _ = descriptor.RequestType.Should().Be(requestType);

        _ = descriptor.ResponseType.Should().Be(responseType);

        _ = descriptor.ServiceIdentity.Should().Be(serviceIdentity);
    }

    [Fact]
    public void HasResponse_WhenResponseTypeIsNull_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor descriptor = new(
            "global::Application.DeleteProductCommand",
            null,
            "DeleteProductHandlerIdentity");

        // Act
        bool result = descriptor.HasResponse;

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void HasResponse_WhenResponseTypeIsNotNull_ReturnsTrue()
    {
        // Arrange
        RequestDescriptor descriptor = new(
            "global::Application.CreateProductCommand",
            "int",
            "CreateProductHandlerIdentity");

        // Act
        bool result = descriptor.HasResponse;

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenDescriptorsAreIdentical_ReturnsTrue()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            "Response",
            "Identity");

        RequestDescriptor second = new(
            "Request",
            "Response",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenRequestTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor first = new(
            "FirstRequest",
            "Response",
            "Identity");

        RequestDescriptor second = new(
            "SecondRequest",
            "Response",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenResponseTypesAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            "int",
            "Identity");

        RequestDescriptor second = new(
            "Request",
            "string",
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
        RequestDescriptor first = new(
            "Request",
            "Response",
            "FirstIdentity");

        RequestDescriptor second = new(
            "Request",
            "Response",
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
        RequestDescriptor descriptor = new(
            "Request",
            "Response",
            "Identity");

        // Act
        bool result = descriptor.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenResponseTypesAreBothNull_ReturnsTrue()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            null,
            "Identity");

        RequestDescriptor second = new(
            "Request",
            null,
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOnlyOneResponseTypeIsNull_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            null,
            "Identity");

        RequestDescriptor second = new(
            "Request",
            "Response",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestDescriptor descriptor = new(
            "Request",
            "Response",
            "Identity");

        object other = new RequestDescriptor(
            "Request",
            "Response",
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
        RequestDescriptor descriptor = new(
            "Request",
            "Response",
            "Identity");
        object other = new();

        // Act
        bool result = descriptor.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenRequestTypesDifferOnlyByCase_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            "Response",
            "Identity");

        RequestDescriptor second = new(
            "request",
            "Response",
            "Identity");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenDescriptorsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            "Response",
            "Identity");

        RequestDescriptor second = new(
            "Request",
            "Response",
            "Identity");

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenEqualDescriptorsHaveNullResponse_ReturnsSameHashCode()
    {
        // Arrange
        RequestDescriptor first = new(
            "Request",
            null,
            "Identity");

        RequestDescriptor second = new(
            "Request",
            null,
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
        RequestDescriptor descriptor = new(
            "Request",
            "Response",
            "Identity");

        // Act
        int firstHashCode = descriptor.GetHashCode();

        int secondHashCode = descriptor.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
