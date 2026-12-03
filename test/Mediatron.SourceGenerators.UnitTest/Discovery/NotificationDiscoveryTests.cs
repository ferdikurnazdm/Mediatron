
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class NotificationDiscoveryTests
{
    private static readonly string[] ExpectedNotificationTypes =
        [
            "global::Application.ProductCreatedEvent",
            "global::Application.ProductUpdatedEvent",
            "global::Application.ProductDeletedEvent"
        ];





    [Fact]
    public void IsCandidate_WhenNodeIsClassDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.ClassDeclaration("Notification");

        // Act
        bool result = NotificationDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsStructDeclaration_ReturnsTrue()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.StructDeclaration("Notification");

        // Act
        bool result = NotificationDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void IsCandidate_WhenNodeIsMethodDeclaration_ReturnsFalse()
    {
        // Arrange
        SyntaxNode node = SyntaxFactory.MethodDeclaration(
            SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)),
            "Execute");

        // Act
        bool result = NotificationDiscovery.IsCandidate(
            node,
            TestContext.Current.CancellationToken);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Theory]
    [InlineData("public sealed class ProductCreatedEvent : INotification { }")]
    [InlineData("public sealed record ProductCreatedEvent : INotification;")]
    [InlineData("public struct ProductCreatedEvent : INotification { }")]
    [InlineData("public readonly record struct ProductCreatedEvent : INotification;")]
    public void DiscoverWithDiagnostics_WhenNotificationTypeIsSupported_ReturnsDescriptor(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        NotificationDescriptor notification = result.Notification!;

        _ = notification.NotificationType.Should()
            .Be("global::Application.ProductCreatedEvent");

        _ = notification.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationIsInGlobalNamespace_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            public sealed record ProductCreatedEvent : INotification;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        _ = result.Notification!.NotificationType.Should()
            .Be("global::ProductCreatedEvent");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationIsPublicNestedType_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public static class ProductEvents
            {
                public sealed record Created(int ProductId) : INotification;
            }
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        _ = result.Notification!.NotificationType.Should()
            .Be("global::Application.ProductEvents.Created");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationInheritsNotificationInterface_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public interface IProductEvent : INotification
            {
            }

            public sealed record ProductCreatedEvent : IProductEvent;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        _ = result.Notification!.NotificationType.Should()
            .Be("global::Application.ProductCreatedEvent");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationInheritsAbstractNotification_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public abstract record ProductEvent : INotification;

            public sealed record ProductCreatedEvent : ProductEvent;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        _ = result.Notification!.NotificationType.Should()
            .Be("global::Application.ProductCreatedEvent");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationIsPartial_ReturnsSingleDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed partial class ProductCreatedEvent : INotification
            {
            }

            public sealed partial class ProductCreatedEvent
            {
                public int ProductId { get; init; }
            }
            """;

        // Act
        ImmutableArray<NotificationDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().ContainSingle();
        _ = results[0].Diagnostic.Should().BeNull();
        _ = results[0].Notification.Should().NotBeNull();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationHasNoHandlers_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductUpdatedEvent : INotification;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();
        _ = result.Notification!.ServiceIdentity.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData("public sealed class Product { }")]
    [InlineData("public abstract class ProductEvent : INotification { }")]
    [InlineData("public interface IProductEvent : INotification { }")]
    [InlineData("public enum ProductStatus { Active }")]
    [InlineData("public sealed record ProductQuery : IRequest<int>;")]
    [InlineData("public sealed record ProductCommand : IRequest;")]
    public void DiscoverWithDiagnostics_WhenTypeIsNotSupportedNotification_ReturnsNoResult(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        ImmutableArray<NotificationDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenTypeImplementsRequestAndNotification_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductEvent : IRequest, INotification;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Notification.Should().NotBeNull();

        _ = result.Notification!.NotificationType.Should()
            .Be("global::Application.ProductEvent");
    }

    [Theory]
    [InlineData("internal sealed class ProductEvent : INotification { }")]
    [InlineData("internal sealed record ProductEvent : INotification;")]
    [InlineData("internal struct ProductEvent : INotification { }")]
    [InlineData("file sealed record ProductEvent : INotification;")]
    public void DiscoverWithDiagnostics_WhenNotificationIsNotPublic_ReportsMED009(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED009", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNestedNotificationHasInternalContainer_ReportsMED009()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal static class ProductEvents
            {
                public sealed record Created : INotification;
            }
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED009", DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("private")]
    [InlineData("internal")]
    [InlineData("protected")]
    [InlineData("private protected")]
    [InlineData("protected internal")]
    public void DiscoverWithDiagnostics_WhenNestedNotificationIsNotPublic_ReportsMED009(
        string accessibility)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            public class ProductEvents
            {
                {{accessibility}} sealed record Created : INotification;
            }
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED009", DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("public sealed class ProductEvent<T> : INotification { }")]
    [InlineData("public sealed record ProductEvent<T> : INotification;")]
    [InlineData("public struct ProductEvent<T> : INotification { }")]
    public void DiscoverWithDiagnostics_WhenNotificationIsGeneric_ReportsMED010(
        string declaration)
    {
        // Arrange
        string source = $$"""
            using Mediatron;

            namespace Application;

            {{declaration}}
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED010", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationHasGenericContainer_ReportsMED010()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public class Container<T>
            {
                public sealed record ProductCreatedEvent : INotification;
            }
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED010", DiagnosticSeverity.Error);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenDiagnosticIsReported_PreservesSourceLocation()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed record ProductCreatedEvent : INotification;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        _ = result.Diagnostic.Should().NotBeNull();

        Location location = result.Diagnostic!.Location;

        _ = location.IsInSource.Should().BeTrue();
        _ = location.GetLineSpan().Path.Should().Be("Notification.cs");

        string identifier = source.Substring(
            location.SourceSpan.Start,
            location.SourceSpan.Length);

        _ = identifier.Should().Be("ProductCreatedEvent");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenGenericDiagnosticIsReported_PreservesSourceLocation()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductEvent<T> : INotification;
            """;

        // Act
        NotificationDiscoveryResult result = DiscoverSingle(source);

        // Assert
        AssertDiagnostic(result, "MED010", DiagnosticSeverity.Error);

        Location location = result.Diagnostic!.Location;

        _ = location.IsInSource.Should().BeTrue();

        string identifier = source.Substring(
            location.SourceSpan.Start,
            location.SourceSpan.Length);

        _ = identifier.Should().Be("ProductEvent");
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenMultipleNotificationsExist_ReturnsDescriptorForEachNotification()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            public sealed record ProductUpdatedEvent : INotification;

            public sealed record ProductDeletedEvent : INotification;
            """;

        // Act
        ImmutableArray<NotificationDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().HaveCount(3);

        _ = results.Should().OnlyContain(
            result => result.Notification != null && result.Diagnostic == null);

        _ = results.Select(result => result.Notification!.NotificationType)
            .Should().BeEquivalentTo(ExpectedNotificationTypes);
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenNotificationsAreDifferent_ReturnsDifferentServiceIdentities()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;

            public sealed record ProductUpdatedEvent : INotification;
            """;

        // Act
        ImmutableArray<NotificationDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().HaveCount(2);

        _ = results.Select(result => result.Notification!.ServiceIdentity)
            .Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void DiscoverWithDiagnostics_WhenOnlySourceLocationChanges_ReturnsEquivalentDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;
            """;

        string changedSource = "// Leading comment\n\n" + source;

        // Act
        NotificationDiscoveryResult first = DiscoverSingle(source);
        NotificationDiscoveryResult second = DiscoverSingle(changedSource);

        // Assert
        _ = first.Diagnostic.Should().BeNull();
        _ = second.Diagnostic.Should().BeNull();

        _ = first.Equals(second).Should().BeTrue();
        _ = first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void Discover_WhenNotificationIsValid_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            public sealed record ProductCreatedEvent : INotification;
            """;

        // Act
        NotificationDiscoveryTestGenerator generator = RunGenerator(source);

        // Assert
        _ = generator.Descriptors.Should().ContainSingle();

        _ = generator.Descriptors[0].NotificationType.Should()
            .Be("global::Application.ProductCreatedEvent");
    }

    [Fact]
    public void Discover_WhenNotificationIsInvalid_ReturnsNoDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;

            namespace Application;

            internal sealed record ProductCreatedEvent : INotification;
            """;

        // Act
        NotificationDiscoveryTestGenerator generator = RunGenerator(source);

        // Assert
        _ = generator.Descriptors.Should().BeEmpty();
    }

    private static NotificationDiscoveryResult DiscoverSingle(string source) => Discover(source).Single();

    private static ImmutableArray<NotificationDiscoveryResult> Discover(string source)
    {
        NotificationDiscoveryTestGenerator generator = RunGenerator(source);

        return generator.Results.ToImmutableArray();
    }

    private static NotificationDiscoveryTestGenerator RunGenerator(string source)
    {
        CSharpCompilation compilation = DiscoveryCompilationFactory.Create(
            source,
            "Notification.cs");

        NotificationDiscoveryTestGenerator generator = new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        _ = result.Results.Should().ContainSingle();
        _ = result.Results[0].Exception.Should().BeNull();

        return generator;
    }

    private static void AssertDiagnostic(
        NotificationDiscoveryResult result,
        string diagnosticId,
        DiagnosticSeverity severity)
    {
        _ = result.Notification.Should().BeNull();
        _ = result.Diagnostic.Should().NotBeNull();

        _ = result.Diagnostic!.Id.Should().Be(diagnosticId);
        _ = result.Diagnostic.Severity.Should().Be(severity);
    }

    private sealed class NotificationDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<NotificationDiscoveryResult> Results { get; } = [];

        public List<NotificationDescriptor> Descriptors { get; } = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<NotificationDiscoveryResult?> results =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationDiscovery.IsCandidate,
                    NotificationDiscovery.DiscoverWithDiagnostics);

            IncrementalValuesProvider<NotificationDescriptor?> descriptors =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationDiscovery.IsCandidate,
                    NotificationDiscovery.Discover);

            context.RegisterSourceOutput(
                results,
                (_, result) =>
                {
                    if (result is not null)
                    {
                        Results.Add(result);
                    }
                });

            context.RegisterSourceOutput(
                descriptors,
                (_, descriptor) =>
                {
                    if (descriptor is not null)
                    {
                        Descriptors.Add(descriptor);
                    }
                });
        }
    }
}
