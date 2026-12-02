
using FluentAssertions;

using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class NotificationDiscoveryResultTests
{
    [Fact]
    public void Success_WhenCalled_InitializesNotification()
    {
        // Arrange
        NotificationDescriptor notification = CreateNotification();

        // Act
        NotificationDiscoveryResult result = NotificationDiscoveryResult.Success(notification);

        // Assert
        _ = result.Notification.Should().BeSameAs(notification);
        _ = result.Diagnostic.Should().BeNull();
    }

    [Fact]
    public void Failure_WhenCalled_InitializesDiagnostic()
    {
        // Arrange
        Diagnostic diagnostic = CreateDiagnostic();

        // Act
        NotificationDiscoveryResult result = NotificationDiscoveryResult.Failure(diagnostic);

        // Assert
        _ = result.Notification.Should().BeNull();
        _ = result.Diagnostic.Should().BeSameAs(diagnostic);
    }

    [Fact]
    public void Equals_WhenSuccessfulResultsAreIdentical_ReturnsTrue()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Success(CreateNotification());

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Success(CreateNotification());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenNotificationsAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Success(CreateNotification("FirstNotification"));

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Success(CreateNotification("SecondNotification"));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenServiceIdentitiesAreDifferent_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Success(CreateNotification(serviceIdentity: "FirstIdentity"));

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Success(CreateNotification(serviceIdentity: "SecondIdentity"));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveEquivalentDiagnostics_ReturnsTrue()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Failure(CreateDiagnostic());

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(CreateDiagnostic());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenFailedResultsHaveDifferentDiagnostics_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Failure(CreateDiagnostic("FirstNotification"));

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(CreateDiagnostic("SecondNotification"));

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenDiagnosticIdsAreDifferent_ReturnsFalse()
    {
        // Arrange
        Diagnostic nonPublicDiagnostic = CreateDiagnostic();

        Diagnostic genericDiagnostic = Diagnostic.Create(
            DiagnosticDescriptors.GenericNotification,
            Location.None,
            "Notification");

        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Failure(nonPublicDiagnostic);

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(genericDiagnostic);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenDiagnosticLocationsAreDifferent_ReturnsFalse()
    {
        // Arrange
        Diagnostic firstDiagnostic = CreateDiagnostic(
            location: CreateLocation(startLine: 1));

        Diagnostic secondDiagnostic = CreateDiagnostic(
            location: CreateLocation(startLine: 5));

        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Failure(firstDiagnostic);

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(secondDiagnostic);

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSuccessfulAndFailedResults_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Success(CreateNotification());

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(CreateDiagnostic());

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithSameInstance_ReturnsTrue()
    {
        // Arrange
        NotificationDiscoveryResult discoveryResult =
            NotificationDiscoveryResult.Success(CreateNotification());

        // Act
        bool result = discoveryResult.Equals(discoveryResult);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenOtherResultIsNull_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult discoveryResult =
            NotificationDiscoveryResult.Success(CreateNotification());

        // Act
        bool result = discoveryResult.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_WhenComparedWithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        NotificationDiscoveryResult discoveryResult =
            NotificationDiscoveryResult.Success(CreateNotification());

        object other = NotificationDiscoveryResult.Success(CreateNotification());

        // Act
        bool result = discoveryResult.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WhenComparedWithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        NotificationDiscoveryResult discoveryResult =
            NotificationDiscoveryResult.Success(CreateNotification());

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
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Success(CreateNotification());

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Success(CreateNotification());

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
        NotificationDiscoveryResult first =
            NotificationDiscoveryResult.Failure(CreateDiagnostic());

        NotificationDiscoveryResult second =
            NotificationDiscoveryResult.Failure(CreateDiagnostic());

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
        NotificationDiscoveryResult discoveryResult =
            NotificationDiscoveryResult.Success(CreateNotification());

        // Act
        int firstHashCode = discoveryResult.GetHashCode();
        int secondHashCode = discoveryResult.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    private static NotificationDescriptor CreateNotification(
        string notificationType = "Notification",
        string serviceIdentity = "Identity")
    {
        return new NotificationDescriptor(
            notificationType,
            serviceIdentity);
    }

    private static Diagnostic CreateDiagnostic(
        string notificationType = "Notification",
        Location? location = null)
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.NonPublicNotification,
            location ?? Location.None,
            notificationType);
    }

    private static Location CreateLocation(
        string filePath = "Notification.cs",
        int startLine = 0)
    {
        TextSpan textSpan = new(startLine * 20, 12);

        LinePositionSpan lineSpan = new(
            new LinePosition(startLine, 0),
            new LinePosition(startLine, 12));

        return Location.Create(
            filePath,
            textSpan,
            lineSpan);
    }
}
