using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class BehaviorDiscoveryResultTests
{

    [Fact]
    public void Constructor_WithBehaviors_InitializesBehaviors()
    {
        // Arrange
        ImmutableArray<BehaviorDescriptor> behaviors =
            [FirstBehavior, SecondBehavior];

        // Act
        BehaviorDiscoveryResult result = new(
            behaviors,
            ImmutableArray<Diagnostic>.Empty);

        // Assert
        _ = result.Behaviors.Should().Equal(
            FirstBehavior,
            SecondBehavior);

        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithDiagnostics_InitializesDiagnostics()
    {
        // Arrange
        Diagnostic diagnostic = CreateDiagnostic(
            "InvalidBehavior");

        // Act
        BehaviorDiscoveryResult result = new(
            ImmutableArray<BehaviorDescriptor>.Empty,
            [diagnostic]);

        // Assert
        _ = result.Behaviors.Should().BeEmpty();

        _ = result.Diagnostics.Should().ContainSingle()
            .Which.Should().Be(diagnostic);
    }

    [Fact]
    public void Constructor_WithBehaviorsAndDiagnostics_InitializesBothCollections()
    {
        // Arrange
        Diagnostic diagnostic = CreateDiagnostic(
            "InvalidBehavior");

        // Act
        BehaviorDiscoveryResult result = new(
            [FirstBehavior],
            [diagnostic]);

        // Assert
        _ = result.Behaviors.Should().ContainSingle()
            .Which.Should().Be(FirstBehavior);

        _ = result.Diagnostics.Should().ContainSingle()
            .Which.Should().Be(diagnostic);
    }

    [Fact]
    public void Constructor_WithDefaultBehaviors_NormalizesBehaviorsToEmpty()
    {
        // Arrange
        ImmutableArray<BehaviorDescriptor> behaviors = default;

        // Act
        BehaviorDiscoveryResult result = new(
            behaviors,
            ImmutableArray<Diagnostic>.Empty);

        // Assert
        _ = result.Behaviors.IsDefault.Should().BeFalse();

        _ = result.Behaviors.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithDefaultDiagnostics_NormalizesDiagnosticsToEmpty()
    {
        // Arrange
        ImmutableArray<Diagnostic> diagnostics = default;

        // Act
        BehaviorDiscoveryResult result = new(
            ImmutableArray<BehaviorDescriptor>.Empty,
            diagnostics);

        // Assert
        _ = result.Diagnostics.IsDefault.Should().BeFalse();

        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithDefaultCollections_NormalizesBothCollectionsToEmpty()
    {
        // Arrange
        ImmutableArray<BehaviorDescriptor> behaviors = default;

        ImmutableArray<Diagnostic> diagnostics = default;

        // Act
        BehaviorDiscoveryResult result =
            new(behaviors, diagnostics);

        // Assert
        _ = result.Behaviors.IsDefault.Should().BeFalse();

        _ = result.Diagnostics.IsDefault.Should().BeFalse();

        _ = result.Behaviors.Should().BeEmpty();

        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Equals_WithSameInstance_ReturnsTrue()
    {
        // Arrange
        BehaviorDiscoveryResult result =
            new([FirstBehavior], []);

        // Act
        bool isEqual = result.Equals(result);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithNull_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult result =
            new([FirstBehavior], []);

        // Act
        bool isEqual = result.Equals(null);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithEquivalentBehaviors_ReturnsTrue()
    {
        // Arrange
        BehaviorDescriptor equivalentBehavior = new(
            FirstBehavior.ServiceType,
            FirstBehavior.ImplementationType,
            FirstBehavior.IsOpenGeneric);

        BehaviorDiscoveryResult first =
            new(
                [FirstBehavior],
                []);

        BehaviorDiscoveryResult second =
            new(
                [equivalentBehavior],
                []);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithEquivalentDiagnostics_ReturnsTrue()
    {
        // Arrange
        Diagnostic firstDiagnostic =
            CreateDiagnostic("InvalidBehavior");

        Diagnostic secondDiagnostic =
            CreateDiagnostic("InvalidBehavior");

        BehaviorDiscoveryResult first =
            new(
                [],
                [firstDiagnostic]);

        BehaviorDiscoveryResult second =
            new(
                [],
                [secondDiagnostic]);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithEquivalentBehaviorsAndDiagnostics_ReturnsTrue()
    {
        // Arrange
        BehaviorDescriptor equivalentBehavior = new(
            FirstBehavior.ServiceType,
            FirstBehavior.ImplementationType,
            FirstBehavior.IsOpenGeneric);

        BehaviorDiscoveryResult first = new(
            [FirstBehavior],
            [CreateDiagnostic("InvalidBehavior")]);

        BehaviorDiscoveryResult second = new(
            [equivalentBehavior],
            [CreateDiagnostic("InvalidBehavior")]);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentBehaviors_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult first =
            new(
                [FirstBehavior],
                []);

        BehaviorDiscoveryResult second =
            new(
                [SecondBehavior],
                []);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentBehaviorCounts_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult first =
            new(
                [FirstBehavior],
                []);

        BehaviorDiscoveryResult second =
            new(
                [FirstBehavior, SecondBehavior],
                []);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentBehaviorOrder_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult first =
            new(
                [FirstBehavior, SecondBehavior],
                []);

        BehaviorDiscoveryResult second =
            new(
                [SecondBehavior, FirstBehavior],
                []);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentDiagnostics_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult first = new(
            [],
            [CreateDiagnostic("FirstInvalidBehavior")]);

        BehaviorDiscoveryResult second = new(
            [],
            [CreateDiagnostic("SecondInvalidBehavior")]);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentDiagnosticCounts_ReturnsFalse()
    {
        // Arrange
        Diagnostic diagnostic = CreateDiagnostic("InvalidBehavior");

        BehaviorDiscoveryResult first =
            new(
                [],
                []);

        BehaviorDiscoveryResult second =
            new(
                [],
                [diagnostic]);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentDiagnosticOrder_ReturnsFalse()
    {
        // Arrange
        Diagnostic firstDiagnostic =
            CreateDiagnostic("FirstInvalidBehavior");

        Diagnostic secondDiagnostic =
            CreateDiagnostic("SecondInvalidBehavior");

        BehaviorDiscoveryResult first =
            new(
                [],
                [firstDiagnostic, secondDiagnostic]);

        BehaviorDiscoveryResult second =
            new(
                [],
                [secondDiagnostic, firstDiagnostic]);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDefaultAndEmptyCollections_ReturnsTrue()
    {
        // Arrange
        BehaviorDiscoveryResult first =
            new(
                default,
                default);

        BehaviorDiscoveryResult second =
            new(
                [],
                []);

        // Act
        bool isEqual = first.Equals(second);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithEquivalentObject_ReturnsTrue()
    {
        // Arrange
        BehaviorDiscoveryResult result =
            new(
                [FirstBehavior],
                []);

        object other = new BehaviorDiscoveryResult(
            [FirstBehavior],
            []);

        // Act
        bool isEqual = result.Equals(other);

        // Assert
        _ = isEqual.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentObjectType_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult result =
            new(
                [FirstBehavior],
                []);

        object other = new();

        // Act
        bool isEqual = result.Equals(other);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNullObject_ReturnsFalse()
    {
        // Arrange
        BehaviorDiscoveryResult result =
            new(
                [FirstBehavior],
                []);

        object? other = null;

        // Act
        bool isEqual = result.Equals(other);

        // Assert
        _ = isEqual.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithEquivalentResults_ReturnsSameHashCode()
    {
        // Arrange
        BehaviorDescriptor equivalentBehavior = new(
            FirstBehavior.ServiceType,
            FirstBehavior.ImplementationType,
            FirstBehavior.IsOpenGeneric);

        BehaviorDiscoveryResult first = new(
            [FirstBehavior, SecondBehavior],
            [CreateDiagnostic("InvalidBehavior")]);

        BehaviorDiscoveryResult second = new(
            [equivalentBehavior, SecondBehavior],
            [CreateDiagnostic("InvalidBehavior")]);

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WithDefaultAndEmptyCollections_ReturnsSameHashCode()
    {
        // Arrange
        BehaviorDiscoveryResult first =
            new(
                default,
                default);

        BehaviorDiscoveryResult second =
            new(
                [],
                []);

        // Act
        int firstHashCode = first.GetHashCode();

        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_WithSameInstance_ReturnsConsistentHashCode()
    {
        // Arrange
        BehaviorDiscoveryResult result = new(
            [FirstBehavior],
            [CreateDiagnostic("InvalidBehavior")]);

        // Act
        int firstHashCode = result.GetHashCode();

        int secondHashCode = result.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }
}
