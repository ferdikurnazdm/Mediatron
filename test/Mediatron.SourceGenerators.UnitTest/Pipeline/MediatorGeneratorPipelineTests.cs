namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineTests
{
    [Fact]
    public void Generate_WithoutBehaviors_PreservesDirectDispatch()
    {
        // Arrange
        string source = ApplicationSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Twice());

        _ = generatedSource.Should().NotContain("PipelineExecutor");

        _ = generatedSource.Should().NotContain("IPipelineBehavior");
    }

    [Fact]
    public void Generate_WithOpenVoidBehavior_RegistersBehavior()
    {
        // Arrange
        string source = ApplicationSource + "\n" + OpenVoidBehaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "typeof(global::Mediatron.IPipelineBehavior<>)");

        _ = generatedSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<>)");
    }

    [Fact]
    public void Generate_WithOpenResponseBehavior_RegistersBehavior()
    {
        // Arrange
        string source = ApplicationSource + "\n" + OpenResponseBehaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "typeof(global::Mediatron.IPipelineBehavior<,>)");

        _ = generatedSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)");
    }

    [Fact]
    public void Generate_WithClosedBehavior_RegistersBehavior()
    {
        // Arrange
        string source = ApplicationSource + "\n" + ClosedBehaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "global::Mediatron.IPipelineBehavior<global::Application.CreateCommand, int>");

        _ = generatedSource.Should().Contain(
            "global::Application.CreateBehavior>();");
    }

    [Fact]
    public void Generate_WithOpenAndClosedBehaviors_RegistersAllBehaviors()
    {
        // Arrange
        string source = string.Join(
            "\n",
            ApplicationSource,
            OpenVoidBehaviorSource,
            OpenResponseBehaviorSource,
            ClosedBehaviorSource);

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<>)",
            Exactly.Once());

        _ = generatedSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)",
            Exactly.Once());

        _ = generatedSource.Should().Contain(
            "global::Application.CreateBehavior>();",
            Exactly.Once());
    }

    [Fact]
    public void Generate_WithDiscoveredBehavior_GeneratesPipelineDispatchForAllRequests()
    {
        // Arrange
        string source = ApplicationSource + "\n" + ClosedBehaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = result.Diagnostics.Should().BeEmpty();

        _ = generatedSource.Should().Contain(
            "return global::Mediatron.PipelineExecutor.ExecuteAsync(",
            Exactly.Twice());

        _ = generatedSource.Should().NotContain(
            "return handler.Handle(request, cancellationToken);");
    }

    [Fact]
    public void Generate_WithBehaviors_PreservesNotificationPublishing()
    {
        // Arrange
        GeneratorDriverRunResult directResult = Generate(ApplicationSource);

        string source = ApplicationSource + "\n" + ClosedBehaviorSource;

        // Act
        GeneratorDriverRunResult pipelineResult = Generate(source);

        // Assert
        GeneratedSourceResult directNotification = directResult.Results
            .SelectMany(result => result.GeneratedSources)
            .Single(result => result.HintName.StartsWith(
                "Mediator.Notification.",
                StringComparison.Ordinal));

        GeneratedSourceResult pipelineNotification = pipelineResult.Results
            .SelectMany(result => result.GeneratedSources)
            .Single(result => result.HintName.StartsWith(
                "Mediator.Notification.",
                StringComparison.Ordinal));

        _ = pipelineNotification.HintName.Should().Be(directNotification.HintName);

        _ = pipelineNotification.SourceText.ToString().Should().Be(
            directNotification.SourceText.ToString());
    }

    [Fact]
    public void Generate_WithBehaviors_RegistersMediatorOnlyOnce()
    {
        // Arrange
        string source = string.Join(
            "\n",
            ApplicationSource,
            OpenVoidBehaviorSource,
            OpenResponseBehaviorSource,
            ClosedBehaviorSource);

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        string generatedSource = GetCombinedSource(result);

        _ = generatedSource.Should().Contain(
            "services.AddScoped<IMediator, Mediator>();",
            Exactly.Once());
    }

    [Fact]
    public void Generate_WithInaccessibleBehavior_ReportsMED011Diagnostic()
    {
        // Arrange
        const string behaviorSource = """
            internal class BehaviorContainer
            {
                private sealed class LoggingBehavior<TRequest>
                    : IPipelineBehavior<TRequest>
                    where TRequest : IRequest
                {
                    public Task Handle(
                        TRequest request,
                        RequestHandlerDelegate next,
                        CancellationToken cancellationToken)
                    {
                        return next();
                    }
                }
            }
            """;

        string source = ApplicationSource + "\n" + behaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED011");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        string generatedSource = GetCombinedSource(result);

        _ = generatedSource.Should().NotContain("PipelineExecutor");

        _ = generatedSource.Should().NotContain("LoggingBehavior");
    }

    [Fact]
    public void Generate_WithInvalidOpenGenericBehavior_ReportsMED012Diagnostic()
    {
        // Arrange
        const string behaviorSource = """
            internal sealed class LoggingBehavior<TRequest, TExtra>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        string source = ApplicationSource + "\n" + behaviorSource;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        string generatedSource = GetCombinedSource(result);

        _ = generatedSource.Should().NotContain("PipelineExecutor");

        _ = generatedSource.Should().NotContain("LoggingBehavior");
    }

    [Fact]
    public void Generate_WithBehaviorOnlyAssembly_DoesNotGenerateMediator()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            internal sealed class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        GeneratorDriverRunResult result = Generate(source);

        // Assert
        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.GeneratedTrees.Should().BeEmpty();
    }
}
