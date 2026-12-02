using FluentAssertions;

using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed class RequestHandlerBinderResultTests
{
    [Fact]
    public void Success_WhenCalled_InitializesPair()
    {
        // Arrange
        RequestHandlerBinderPair pair = CreatePair();

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinderResult.Success(pair);

        // Assert
        _ = result.Pair.Should().BeSameAs(pair);
        _ = result.Diagnostic.Should().BeNull();
    }

    [Fact]
    public void Failure_WhenCalled_InitializesDiagnostic()
    {
        // Arrange
        Diagnostic diagnostic = CreateMissingHandlerDiagnostic();

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinderResult.Failure(diagnostic);

        // Assert
        _ = result.Pair.Should().BeNull();
        _ = result.Diagnostic.Should().BeSameAs(diagnostic);
    }

    [Fact]
    public void Equals_WhenSuccessfulResultsAreIdentical_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderResult first = RequestHandlerBinderResult.Success(CreatePair());
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Success(CreatePair());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenSuccessfulResultsHaveDifferentPairs_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderPair firstPair = CreatePair("FirstHandler");
        RequestHandlerBinderPair secondPair = CreatePair("SecondHandler");

        RequestHandlerBinderResult first = RequestHandlerBinderResult.Success(firstPair);
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Success(secondPair);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveEquivalentDiagnostics_ReturnsTrue()
    {
        // Arrange
        Diagnostic firstDiagnostic = CreateMissingHandlerDiagnostic();
        Diagnostic secondDiagnostic = CreateMissingHandlerDiagnostic();

        RequestHandlerBinderResult first = RequestHandlerBinderResult.Failure(firstDiagnostic);
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Failure(secondDiagnostic);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveDifferentDiagnostics_ReturnsFalse()
    {
        // Arrange
        Diagnostic firstDiagnostic = CreateMissingHandlerDiagnostic("FirstRequest");
        Diagnostic secondDiagnostic = CreateMissingHandlerDiagnostic("SecondRequest");

        RequestHandlerBinderResult first = RequestHandlerBinderResult.Failure(firstDiagnostic);
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Failure(secondDiagnostic);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenResultsHaveDifferentDiagnosticIds_ReturnsFalse()
    {
        // Arrange
        Diagnostic missingHandler = CreateMissingHandlerDiagnostic();

        Diagnostic multipleHandlers = Diagnostic.Create(
            DiagnosticDescriptors.MultipleRequestHandlers,
            Location.None,
            "Request",
            "FirstHandler, SecondHandler");

        RequestHandlerBinderResult first = RequestHandlerBinderResult.Failure(missingHandler);
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Failure(multipleHandlers);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSuccessfulAndFailedResults_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderResult first = RequestHandlerBinderResult.Success(CreatePair());

        RequestHandlerBinderResult second = RequestHandlerBinderResult.Failure(CreateMissingHandlerDiagnostic());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderResult bindingResult = RequestHandlerBinderResult.Success(CreatePair());

        // Act
        bool result = bindingResult.Equals(bindingResult);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherResultIsNull_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderResult bindingResult = RequestHandlerBinderResult.Success(CreatePair());

        // Act
        bool result = bindingResult.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestHandlerBinderResult bindingResult = RequestHandlerBinderResult.Success(CreatePair());

        object other = RequestHandlerBinderResult.Success(CreatePair());

        // Act
        bool result = bindingResult.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        RequestHandlerBinderResult bindingResult = RequestHandlerBinderResult.Success(CreatePair());

        object other = new();

        // Act
        bool result = bindingResult.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenSuccessfulResultsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestHandlerBinderResult first = RequestHandlerBinderResult.Success(CreatePair());
        RequestHandlerBinderResult second = RequestHandlerBinderResult.Success(CreatePair());

        // Act
        int firstHashCode = first.GetHashCode();
        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WhenFailedResultsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestHandlerBinderResult first = RequestHandlerBinderResult.Failure(CreateMissingHandlerDiagnostic());

        RequestHandlerBinderResult second = RequestHandlerBinderResult.Failure(CreateMissingHandlerDiagnostic());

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
        RequestHandlerBinderResult bindingResult =
            RequestHandlerBinderResult.Success(CreatePair());

        // Act
        int firstHashCode = bindingResult.GetHashCode();
        int secondHashCode = bindingResult.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static RequestHandlerBinderPair CreatePair(
        string implementationType = "Handler")
    {
        RequestDescriptor request = new(
            "Request",
            "Response",
            "Identity");

        RequestHandlerDescriptor handler = new(
            "Service",
            implementationType,
            "Identity");

        return new RequestHandlerBinderPair(request, handler);
    }

    private static Diagnostic CreateMissingHandlerDiagnostic(
        string requestType = "Request")
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.MissingRequestHandler,
            Location.None,
            requestType);
    }
}
