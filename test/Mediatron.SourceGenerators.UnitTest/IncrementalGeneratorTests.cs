
using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class IncrementalGeneratorTests
{
    private const string RegistrationHint = "ServiceCollectionExtensions.g.cs";

    private static readonly string RequestHint =
        HintNameGenerator.CreateRequestHintName("global::Application.ProductQuery");

    private static readonly string DeleteCommandHint =
        HintNameGenerator.CreateRequestHintName("global::Application.DeleteCommand");

    [Fact]
    public void Generate_WhenCompilationIsUnchanged_ReusesValidatedRequests()
    {
        // Arrange
        CSharpCompilation compilation = GeneratedCompilationFactory.Create(
            GeneratedTestSources.Application);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        // Act
        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        AssertStepReused(result, "ValidatedRequests");
        AssertStepReused(result, "HandlerLookup");
    }

    [Fact]
    public void Generate_WhenHandlerBodyChanges_ReusesRequestAndLookup()
    {
        // Arrange
        string changed = GeneratedTestSources.Application.Replace(
            "Task.FromResult(request.Id)",
            "Task.FromResult(request.Id + 1)");

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");
        AssertStepReused(second, "HandlerLookup");

        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenHandlerNameChanges_ReusesRequestAndUpdatesRegistration()
    {
        // Arrange
        string changed = GeneratedTestSources.Application.Replace(
            "ProductHandler",
            "RenamedHandler");

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");

        AssertSourceUnchanged(first, second, RequestHint);

        string firstRegistration = GeneratedCompilationFactory.GetSource(
            first,
            RegistrationHint);

        string secondRegistration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = secondRegistration.Should().Contain("RenamedHandler");
        _ = secondRegistration.Should().NotContain("ProductHandler");
        _ = secondRegistration.Should().NotBe(firstRegistration);
    }

    [Fact]
    public void Generate_WhenOnlyRequestLocationChanges_ReusesValidatedRequest()
    {
        // Arrange
        string changed = "// Leading comment\n\n" + GeneratedTestSources.Application;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");

        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenNewRequestIsAdded_PreservesExistingRequestSource()
    {
        // Arrange
        string changed = GeneratedTestSources.Application +
                        GeneratedTestSources.VoidRequest;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertSourceUnchanged(first, second, RequestHint);

        _ = second.Results.Single().GeneratedSources
            .Select(source => source.HintName)
            .Should().Contain(DeleteCommandHint);
    }

    [Fact]
    public void Generate_WhenDuplicateHandlerIsAdded_RemovesPreviouslyGeneratedRequest()
    {
        // Arrange
        string changed = GeneratedTestSources.Application +
                        GeneratedTestSources.DuplicateHandler;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        _ = first.Results.Single().GeneratedSources.Should().NotBeEmpty();

        _ = second.Diagnostics.Should().ContainSingle(item => item.Id == "MED008");

        _ = second.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenMissingHandlerMoves_UpdatesDiagnosticLocation()
    {
        // Arrange
        const string original = "using Mediatron; public sealed record MissingCommand : IRequest;";

        string changed = "// Leading comment\n" + original;

        CSharpCompilation compilation = GeneratedCompilationFactory.Create(original);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        Diagnostic first = driver.GetRunResult().Diagnostics.Single();

        // Act
        compilation = compilation.ReplaceSyntaxTree(
            compilation.SyntaxTrees.Single(),
            GeneratedCompilationFactory.Parse(changed));

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        Diagnostic second = driver.GetRunResult().Diagnostics.Single();

        // Assert
        _ = first.Id.Should().Be("MED007");
        _ = second.Id.Should().Be("MED007");

        _ = second.Location.SourceSpan.Start.Should()
            .BeGreaterThan(first.Location.SourceSpan.Start);

        _ = changed.Substring(
                second.Location.SourceSpan.Start,
                second.Location.SourceSpan.Length)
            .Should().Be("MissingCommand");
    }

    private static (GeneratorDriverRunResult First, GeneratorDriverRunResult Second) RunEdit(
        string changed)
    {
        CSharpCompilation compilation = GeneratedCompilationFactory.Create(
            GeneratedTestSources.Application);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        GeneratorDriverRunResult first = driver.GetRunResult();

        compilation = compilation.ReplaceSyntaxTree(
            compilation.SyntaxTrees.Single(),
            GeneratedCompilationFactory.Parse(changed));

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult second = driver.GetRunResult();

        _ = first.Results.Single().Exception.Should().BeNull();
        _ = second.Results.Single().Exception.Should().BeNull();

        return (first, second);
    }

    private static void AssertStepReused(
        GeneratorDriverRunResult result,
        string name)
    {
        IncrementalStepRunReason[] reasons = result.Results.Single()
            .TrackedSteps[name]
            .SelectMany(step => step.Outputs)
            .Select(output => output.Reason)
            .ToArray();

        _ = reasons.Should().NotBeEmpty();

        _ = reasons.Should().OnlyContain(
            reason => reason == IncrementalStepRunReason.Cached ||
                      reason == IncrementalStepRunReason.Unchanged);
    }

    private static void AssertSourceUnchanged(
        GeneratorDriverRunResult first,
        GeneratorDriverRunResult second,
        string hint)
    {
        string firstSource = GeneratedCompilationFactory.GetSource(first, hint);
        string secondSource = GeneratedCompilationFactory.GetSource(second, hint);

        _ = secondSource.Should().Be(firstSource);
    }



    private const string NotificationSource = """

    public sealed record ProductCreatedEvent : INotification;

    internal sealed class ProductCreatedHandler : INotificationHandler<ProductCreatedEvent>
    {
        public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
    """;

    private const string AdditionalNotificationHandlerSource = """

    internal sealed class AdditionalHandler : INotificationHandler<ProductCreatedEvent>
    {
        public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
    """;

    private static readonly string NotificationHint =
        HintNameGenerator.CreateNotificationHintName("global::Application.ProductCreatedEvent");

    [Fact]
    public void Generate_WhenNotificationCompilationIsUnchanged_ReusesNotificationPipeline()
    {
        // Arrange
        string source = GeneratedTestSources.Application + NotificationSource;

        CSharpCompilation compilation = GeneratedCompilationFactory.Create(source);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        // Act
        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        AssertStepReused(result, "ValidatedNotifications");
        AssertStepReused(result, "NotificationHandlerLookup");
        AssertStepReused(result, "NotificationHandlerBinding");
        AssertStepReused(result, "ValidatedRequests");
    }

    [Fact]
    public void Generate_WhenNotificationHandlerBodyChanges_ReusesNotificationAndLookup()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = original.Replace(
            "return Task.CompletedTask;",
            "return Task.Delay(1, cancellationToken);",
            StringComparison.Ordinal);

        _ = changed.Should().NotBe(original);

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");
        AssertStepReused(second, "NotificationHandlerLookup");
        AssertStepReused(second, "ValidatedRequests");

        AssertSourceUnchanged(first, second, NotificationHint);
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenNotificationHandlerNameChanges_ReusesPublishSource()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = original.Replace(
            "ProductCreatedHandler",
            "RenamedNotificationHandler",
            StringComparison.Ordinal);

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");
        AssertStepReused(second, "ValidatedRequests");
        AssertStepReused(second, "HandlerLookup");

        AssertSourceUnchanged(first, second, NotificationHint);
        AssertSourceUnchanged(first, second, RequestHint);

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().Contain("RenamedNotificationHandler");
        _ = registration.Should().NotContain("ProductCreatedHandler");

        _ = registration.Should().NotBe(
            GeneratedCompilationFactory.GetSource(first, RegistrationHint));
    }

    [Fact]
    public void Generate_WhenNotificationHandlerIsAdded_PreservesExistingMediatorSources()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = original + AdditionalNotificationHandlerSource;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");
        AssertStepReused(second, "ValidatedRequests");
        AssertStepReused(second, "HandlerLookup");

        AssertSourceUnchanged(first, second, NotificationHint);
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, "Mediator.g.cs");

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().Contain("ProductCreatedHandler");
        _ = registration.Should().Contain("AdditionalHandler");
        _ = registration.Should().Contain("INotificationHandler<", Exactly.Twice());
    }

    [Fact]
    public void Generate_WhenLastNotificationHandlerIsRemoved_PreservesPublishSource()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = GeneratedTestSources.Application + """

        public sealed record ProductCreatedEvent : INotification;
        """;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");

        AssertSourceUnchanged(first, second, NotificationHint);
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, "Mediator.g.cs");

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().NotContain("INotificationHandler<");
        _ = registration.Should().Contain("ProductHandler");
    }

    [Fact]
    public void Generate_WhenNotificationIsAdded_PreservesExistingRequestSource()
    {
        // Arrange
        string original = GeneratedTestSources.Application;

        string changed = original + NotificationSource;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, "Mediator.g.cs");

        _ = second.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().Contain(NotificationHint);

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().Contain("ProductCreatedHandler");
    }

    [Fact]
    public void Generate_WhenNotificationIsRemoved_PreservesExistingRequestSource()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = GeneratedTestSources.Application;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, "Mediator.g.cs");

        _ = second.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().NotContain(NotificationHint);

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().NotContain("ProductCreatedHandler");
    }

    [Fact]
    public void Generate_WhenRequestHandlerChanges_ReusesNotificationPipeline()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = original.Replace(
            "ProductHandler",
            "RenamedRequestHandler",
            StringComparison.Ordinal);

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");
        AssertStepReused(second, "NotificationHandlerLookup");
        AssertStepReused(second, "NotificationHandlerBinding");

        AssertSourceUnchanged(first, second, NotificationHint);

        string registration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = registration.Should().Contain("RenamedRequestHandler");
        _ = registration.Should().Contain("ProductCreatedHandler");
    }

    [Fact]
    public void Generate_WhenOnlyNotificationLocationChanges_ReusesValidatedNotification()
    {
        // Arrange
        string original = GeneratedTestSources.Application + NotificationSource;

        string changed = original.Replace(
            "public sealed record ProductCreatedEvent",
            "// Notification comment\npublic sealed record ProductCreatedEvent",
            StringComparison.Ordinal);

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        AssertStepReused(second, "ValidatedNotifications");
        AssertStepReused(second, "NotificationHandlerLookup");

        AssertSourceUnchanged(first, second, NotificationHint);
        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenInvalidNotificationMoves_UpdatesDiagnosticLocation()
    {
        // Arrange
        const string original = """
        using Mediatron;

        internal sealed record ProductCreatedEvent : INotification;
        """;

        string changed = "// Leading comment\n\n" + original;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) =
            RunNotificationEdit(original, changed);

        // Assert
        Diagnostic firstDiagnostic = first.Diagnostics.Should().ContainSingle().Which;
        Diagnostic secondDiagnostic = second.Diagnostics.Should().ContainSingle().Which;

        _ = firstDiagnostic.Id.Should().Be("MED009");
        _ = secondDiagnostic.Id.Should().Be("MED009");

        _ = secondDiagnostic.Location.SourceSpan.Start.Should()
            .BeGreaterThan(firstDiagnostic.Location.SourceSpan.Start);

        _ = changed.Substring(
                secondDiagnostic.Location.SourceSpan.Start,
                secondDiagnostic.Location.SourceSpan.Length)
            .Should().Be("ProductCreatedEvent");
    }

    private static (GeneratorDriverRunResult First, GeneratorDriverRunResult Second)
        RunNotificationEdit(string original, string changed)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        CSharpCompilation compilation = GeneratedCompilationFactory.Create(original);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, cancellationToken);

        GeneratorDriverRunResult first = driver.GetRunResult();

        compilation = compilation.ReplaceSyntaxTree(
            compilation.SyntaxTrees.Single(),
            GeneratedCompilationFactory.Parse(changed));

        driver = driver.RunGenerators(compilation, cancellationToken);

        GeneratorDriverRunResult second = driver.GetRunResult();

        _ = first.Results.Single().Exception.Should().BeNull();
        _ = second.Results.Single().Exception.Should().BeNull();

        return (first, second);
    }

}
