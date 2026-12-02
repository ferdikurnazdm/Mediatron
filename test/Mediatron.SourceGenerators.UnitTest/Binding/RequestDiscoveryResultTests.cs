using FluentAssertions;

using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed class RequestDiscoveryResultTests
{
    [Fact]
    public void Success_WhenCalled_InitializesRequestAndLocation()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();
        Location location = CreateLocation();

        // Act
        RequestDiscoveryResult result = RequestDiscoveryResult.Success(request, location);

        // Assert
        _ = result.Request.Should().BeSameAs(request);
        _ = result.Location.Should().BeSameAs(location);
        _ = result.Diagnostic.Should().BeNull();
    }

    [Fact]
    public void Failure_WhenCalled_InitializesDiagnosticAndLocation()
    {
        // Arrange
        Location location = CreateLocation();
        Diagnostic diagnostic = CreateDiagnostic(location);

        // Act
        RequestDiscoveryResult result = RequestDiscoveryResult.Failure(diagnostic);

        // Assert
        _ = result.Request.Should().BeNull();
        _ = result.Diagnostic.Should().BeSameAs(diagnostic);
        _ = result.Location.Should().BeSameAs(location);
    }

    [Fact]
    public void Equals_WhenSuccessfulResultsAreIdentical_ReturnsTrue()
    {
        // Arrange
        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        RequestDiscoveryResult second = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenRequestsAreDifferent_ReturnsFalse()
    {
        // Arrange
        Location location = CreateLocation();

        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            CreateRequest("FirstRequest"),
            location);

        RequestDiscoveryResult second = RequestDiscoveryResult.Success(
            CreateRequest("SecondRequest"),
            location);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenSourceLocationsAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            request,
            CreateLocation(startLine: 1));

        RequestDiscoveryResult second = RequestDiscoveryResult.Success(
            request,
            CreateLocation(startLine: 5));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenSourceFilePathsAreDifferent_ReturnsFalse()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            request,
            CreateLocation("FirstRequest.cs"));

        RequestDiscoveryResult second = RequestDiscoveryResult.Success(
            request,
            CreateLocation("SecondRequest.cs"));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveEquivalentDiagnostics_ReturnsTrue()
    {
        // Arrange
        RequestDiscoveryResult first = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation()));

        RequestDiscoveryResult second = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation()));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveDifferentDiagnostics_ReturnsFalse()
    {
        // Arrange
        Location location = CreateLocation();

        Diagnostic firstDiagnostic = CreateDiagnostic(location, "FirstRequest");
        Diagnostic secondDiagnostic = CreateDiagnostic(location, "SecondRequest");

        RequestDiscoveryResult first = RequestDiscoveryResult.Failure(firstDiagnostic);
        RequestDiscoveryResult second = RequestDiscoveryResult.Failure(secondDiagnostic);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveDifferentLocations_ReturnsFalse()
    {
        // Arrange
        RequestDiscoveryResult first = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation(startLine: 1)));

        RequestDiscoveryResult second = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation(startLine: 5)));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSuccessfulAndFailedResults_ReturnsFalse()
    {
        // Arrange
        Location location = CreateLocation();

        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            CreateRequest(),
            location);

        RequestDiscoveryResult second = RequestDiscoveryResult.Failure(
            CreateDiagnostic(location));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        RequestDiscoveryResult discoveryResult = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        // Act
        bool result = discoveryResult.Equals(discoveryResult);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherResultIsNull_ReturnsFalse()
    {
        // Arrange
        RequestDiscoveryResult discoveryResult = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        // Act
        bool result = discoveryResult.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestDiscoveryResult discoveryResult = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        object other = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        // Act
        bool result = discoveryResult.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        RequestDiscoveryResult discoveryResult = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        object other = new();

        // Act
        bool result = discoveryResult.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WhenSuccessfulResultsAreEqual_ReturnsSameHashCode()
    {
        // Arrange
        RequestDiscoveryResult first = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        RequestDiscoveryResult second = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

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
        RequestDiscoveryResult first = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation()));

        RequestDiscoveryResult second = RequestDiscoveryResult.Failure(
            CreateDiagnostic(CreateLocation()));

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
        RequestDiscoveryResult discoveryResult = RequestDiscoveryResult.Success(
            CreateRequest(),
            CreateLocation());

        // Act
        int firstHashCode = discoveryResult.GetHashCode();
        int secondHashCode = discoveryResult.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static RequestDescriptor CreateRequest(
        string requestType = "Request")
    {
        return new RequestDescriptor(
            requestType,
            "Response",
            "Identity");
    }

    private static Diagnostic CreateDiagnostic(
        Location location,
        string requestType = "Request")
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.NonPublicRequest,
            location,
            requestType);
    }

    private static Location CreateLocation(
        string filePath = "Request.cs",
        int startLine = 0)
    {
        TextSpan textSpan = new(startLine * 20, 7);

        LinePosition startPosition = new(startLine, 0);
        LinePosition endPosition = new(startLine, 7);

        LinePositionSpan linePositionSpan = new(
            startPosition,
            endPosition);

        return Location.Create(
            filePath,
            textSpan,
            linePositionSpan);
    }
}
