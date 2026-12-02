using FluentAssertions;

using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed class RequestHandlerBinderPairTests
{
    [Fact]
    public void Constructor_WhenCalled_InitializesProperties()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();
        RequestHandlerDescriptor handler = CreateHandler();

        // Act
        RequestHandlerBinderPair pair = new(request, handler);

        // Assert
        _ = pair.Request.Should().BeSameAs(request);
        _ = pair.Handler.Should().BeSameAs(handler);
    }

    [Fact]
    public void Equals_WhenPairsAreIdentical_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderPair first = CreatePair();
        RequestHandlerBinderPair second = CreatePair();

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenRequestsAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor firstRequest = new("FirstRequest", "Response", "Identity");
        RequestDescriptor secondRequest = new("SecondRequest", "Response", "Identity");

        RequestHandlerDescriptor handler = CreateHandler();

        RequestHandlerBinderPair first = new(firstRequest, handler);
        RequestHandlerBinderPair second = new(secondRequest, handler);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenHandlersAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor firstHandler = new("Service", "FirstHandler", "Identity");
        RequestHandlerDescriptor secondHandler = new("Service", "SecondHandler", "Identity");

        RequestHandlerBinderPair first = new(request, firstHandler);
        RequestHandlerBinderPair second = new(request, secondHandler);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderPair pair = CreatePair();

        // Act
        bool result = pair.Equals(pair);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherPairIsNull_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderPair pair = CreatePair();

        // Act
        bool result = pair.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderPair pair = CreatePair();
        object other = CreatePair();

        // Act
        bool result = pair.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderPair pair = CreatePair();
        object other = new();

        // Act
        bool result = pair.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenPairsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestHandlerBinderPair first = CreatePair();
        RequestHandlerBinderPair second = CreatePair();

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
        RequestHandlerBinderPair pair = CreatePair();

        // Act
        int firstHashCode = pair.GetHashCode();
        int secondHashCode = pair.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static RequestDescriptor CreateRequest()
    {
        return new RequestDescriptor(
            "Request",
            "Response",
            "Identity");
    }

    private static RequestHandlerDescriptor CreateHandler()
    {
        return new RequestHandlerDescriptor(
            "Service",
            "Handler",
            "Identity");
    }

    private static RequestHandlerBinderPair CreatePair()
    {
        return new RequestHandlerBinderPair(
            CreateRequest(),
            CreateHandler());
    }
}
