
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Discovery;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class MediatorGeneratorPipelineIncrementalTests
{
    private const string ApplicationSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        public sealed record CreateCommand : IRequest<int>;

        public sealed record DeleteCommand : IRequest;

        public sealed record ProductCreatedEvent : INotification;

        internal sealed class CreateCommandHandler
            : IRequestHandler<CreateCommand, int>
        {
            public Task<int> Handle(
                CreateCommand request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(42);
            }
        }

        internal sealed class DeleteCommandHandler
            : IRequestHandler<DeleteCommand>
        {
            public Task Handle(
                DeleteCommand request,
                CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

    private const string FirstBehaviorSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        internal sealed class LoggingBehavior<TRequest, TResponse>
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

    private const string SecondBehaviorSource = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Application;

        internal sealed class ValidationBehavior<TRequest, TResponse>
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

    [Fact]
    public void Generate_WhenFirstBehaviorIsAdded_EnablesPipelineDispatch()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation();

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree behaviorTree = Parse(FirstBehaviorSource, "LoggingBehavior.cs");

        compilation = compilation.AddSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeFalse();
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(firstResult).Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Twice());

        _ = GetRequestSource(secondResult).Should().Contain(
            "return global::Mediatron.PipelineExecutor.ExecuteAsync(",
            Exactly.Twice());

        _ = GetDependencyInjectionSource(firstResult).Should().NotContain(
            "LoggingBehavior");

        _ = GetDependencyInjectionSource(secondResult).Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)");

        AssertHasBehaviorsModified(secondResult);
    }

    [Fact]
    public void Generate_WhenSecondBehaviorIsAdded_PreservesRequestSource()
    {
        // Arrange
        SyntaxTree firstBehaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(firstBehaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree secondBehaviorTree = Parse(
            SecondBehaviorSource,
            "ValidationBehavior.cs");

        compilation = compilation.AddSyntaxTrees(secondBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeTrue();
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        _ = GetDependencyInjectionSource(secondResult).Should().NotBe(
            GetDependencyInjectionSource(firstResult));

        _ = GetDependencyInjectionSource(secondResult).Should().Contain(
            "typeof(global::Application.ValidationBehavior<,>)");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenBehaviorBodyChanges_PreservesGeneratedSources()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        string updatedSource = FirstBehaviorSource.Replace(
            "return next();",
            "cancellationToken.ThrowIfCancellationRequested(); return next();");

        SyntaxTree updatedBehaviorTree = Parse(
            updatedSource,
            "LoggingBehavior.cs");

        compilation = compilation.ReplaceSyntaxTree(
            behaviorTree,
            updatedBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertHasBehaviorsUnchanged(secondResult);

        AssertStepUnchanged(secondResult, "ValidatedBehaviors");
    }

    [Fact]
    public void Generate_WhenBehaviorIsRenamed_UpdatesOnlyDependencyInjectionSource()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        string updatedSource = FirstBehaviorSource.Replace(
            "LoggingBehavior",
            "PerformanceBehavior");

        SyntaxTree updatedBehaviorTree = Parse(
            updatedSource,
            "LoggingBehavior.cs");

        compilation = compilation.ReplaceSyntaxTree(
            behaviorTree,
            updatedBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        _ = GetNotificationSource(secondResult).Should().Be(
            GetNotificationSource(firstResult));

        _ = GetMediatorSource(secondResult).Should().Be(
            GetMediatorSource(firstResult));

        string dependencyInjectionSource = GetDependencyInjectionSource(secondResult);

        _ = dependencyInjectionSource.Should().Contain(
            "typeof(global::Application.PerformanceBehavior<,>)");

        _ = dependencyInjectionSource.Should().NotContain(
            "LoggingBehavior");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenOneOfMultipleBehaviorsIsRemoved_PreservesPipelineDispatch()
    {
        // Arrange
        SyntaxTree firstBehaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        SyntaxTree secondBehaviorTree = Parse(
            SecondBehaviorSource,
            "ValidationBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(firstBehaviorTree, secondBehaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        compilation = compilation.RemoveSyntaxTrees(secondBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        string dependencyInjectionSource = GetDependencyInjectionSource(secondResult);

        _ = dependencyInjectionSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)");

        _ = dependencyInjectionSource.Should().NotContain(
            "ValidationBehavior");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenLastBehaviorIsRemoved_RestoresDirectDispatch()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        compilation = compilation.RemoveSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeTrue();
        _ = GetHasBehaviors(secondResult).Should().BeFalse();

        _ = GetRequestSource(secondResult).Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Twice());

        _ = GetRequestSource(secondResult).Should().NotContain(
            "PipelineExecutor");

        _ = GetDependencyInjectionSource(secondResult).Should().NotContain(
            "IPipelineBehavior");

        AssertHasBehaviorsModified(secondResult);
    }

    [Fact]
    public void Generate_WhenUnrelatedClassIsAdded_PreservesGeneratedSources()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        const string unrelatedSource = """
            namespace Application;

            internal sealed class ProductService;
            """;

        SyntaxTree unrelatedTree = Parse(
            unrelatedSource,
            "ProductService.cs");

        compilation = compilation.AddSyntaxTrees(unrelatedTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertHasBehaviorsUnchanged(secondResult);

        AssertStepUnchanged(secondResult, "ValidatedBehaviors");
    }

    [Fact]
    public void Generate_WhenFirstBehaviorIsAdded_PreservesNotificationSource()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation();

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        compilation = compilation.AddSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetNotificationSource(secondResult).Should().Be(
            GetNotificationSource(firstResult));

        _ = GetMediatorSource(secondResult).Should().Be(
            GetMediatorSource(firstResult));

        AssertStepUnchanged(secondResult, "ValidatedNotifications");

        AssertStepUnchanged(secondResult, "HasMessages");
    }

    [Fact]
    public void Generate_WithUnchangedCompilation_CachesBehaviorSteps()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertStepCached(secondResult, "BehaviorDiscovery");

        AssertStepCached(secondResult, "ValidatedBehaviors");

        AssertStepCached(secondResult, "HasBehaviors");
    }

    private static CSharpCompilation CreateCompilation()
    {
        return DiscoveryCompilationFactory.Create(
            ApplicationSource,
            "Application.cs");
    }

    private static SyntaxTree Parse(string source, string path)
    {
        CSharpCompilation compilation = CreateCompilation();

        CSharpParseOptions parseOptions =
            (CSharpParseOptions)compilation.SyntaxTrees.First().Options;

        return CSharpSyntaxTree.ParseText(
            source,
            parseOptions,
            path,
            cancellationToken: TestContext.Current.CancellationToken);
    }

    private static GeneratorDriver CreateDriver()
    {
        CSharpCompilation compilation = CreateCompilation();

        CSharpParseOptions parseOptions =
            (CSharpParseOptions)compilation.SyntaxTrees.First().Options;

        return CSharpGeneratorDriver.Create(
            generators: [new MediatorGenerator().AsSourceGenerator()],
            parseOptions: parseOptions,
            driverOptions: new GeneratorDriverOptions(
                disabledOutputs: IncrementalGeneratorOutputKind.None,
                trackIncrementalGeneratorSteps: true));
    }

    private static GeneratorDriver RunGenerator(
        GeneratorDriver driver,
        CSharpCompilation compilation)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        ImmutableArray<Diagnostic> compilationErrors = compilation
            .GetDiagnostics(cancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToImmutableArray();

        _ = compilationErrors.Should().BeEmpty();

        driver = driver.RunGenerators(compilation, cancellationToken);

        _ = driver.GetRunResult().Diagnostics.Should().BeEmpty();

        return driver;
    }

    private static string GetRequestSource(GeneratorDriverRunResult result)
    {
        return string.Join(
            "\n",
            GetGeneratedSources(result)
                .Where(source => source.HintName != "Mediator.g.cs")
                .Where(source => source.HintName.StartsWith(
                    "Mediator.",
                    StringComparison.Ordinal))
                .Where(source => !source.HintName.StartsWith(
                    "Mediator.Notification.",
                    StringComparison.Ordinal))
                .Select(source => source.SourceText.ToString()));
    }

    private static string GetNotificationSource(GeneratorDriverRunResult result)
    {
        return GetGeneratedSources(result)
            .Single(source => source.HintName.StartsWith(
                "Mediator.Notification.",
                StringComparison.Ordinal))
            .SourceText.ToString();
    }

    private static string GetMediatorSource(GeneratorDriverRunResult result)
    {
        return GetGeneratedSources(result)
            .Single(source => source.HintName == "Mediator.g.cs")
            .SourceText.ToString();
    }

    private static string GetDependencyInjectionSource(GeneratorDriverRunResult result)
    {
        return GetGeneratedSources(result)
            .Single(source => source.HintName == "ServiceCollectionExtensions.g.cs")
            .SourceText.ToString();
    }

    private static string GetCombinedSource(GeneratorDriverRunResult result)
    {
        return string.Join(
            "\n",
            GetGeneratedSources(result)
                .Select(source => source.SourceText.ToString()));
    }

    private static IEnumerable<GeneratedSourceResult> GetGeneratedSources(
        GeneratorDriverRunResult result)
    {
        return result.Results
            .SelectMany(generatorResult => generatorResult.GeneratedSources)
            .OrderBy(source => source.HintName, StringComparer.Ordinal);
    }

    private static bool GetHasBehaviors(GeneratorDriverRunResult result)
    {
        ImmutableArray<IncrementalGeneratorRunStep> steps = result.Results
            .Single()
            .TrackedSteps["HasBehaviors"];

        object value = steps
            .SelectMany(step => step.Outputs)
            .Single()
            .Value;

        return (bool)value;
    }

    private static void AssertHasBehaviorsModified(GeneratorDriverRunResult result)
    {
        ImmutableArray<IncrementalStepRunReason> reasons =
            GetStepReasons(result, "HasBehaviors");

        _ = reasons.Should().ContainSingle().Which.Should().Be(
            IncrementalStepRunReason.Modified);
    }

    private static void AssertHasBehaviorsUnchanged(GeneratorDriverRunResult result) => AssertStepUnchanged(result, "HasBehaviors");

    private static void AssertStepUnchanged(
        GeneratorDriverRunResult result,
        string trackingName)
    {
        ImmutableArray<IncrementalStepRunReason> reasons =
            GetStepReasons(result, trackingName);

        _ = reasons.Should().NotBeEmpty();

        _ = reasons.Should().OnlyContain(reason =>
            reason == IncrementalStepRunReason.Cached ||
            reason == IncrementalStepRunReason.Unchanged);
    }

    private static void AssertStepCached(
        GeneratorDriverRunResult result,
        string trackingName)
    {
        ImmutableArray<IncrementalStepRunReason> reasons =
            GetStepReasons(result, trackingName);

        _ = reasons.Should().NotBeEmpty();

        _ = reasons.Should().OnlyContain(reason =>
            reason == IncrementalStepRunReason.Cached);
    }

    private static ImmutableArray<IncrementalStepRunReason> GetStepReasons(
        GeneratorDriverRunResult result,
        string trackingName)
    {
        return result.Results
            .Single()
            .TrackedSteps[trackingName]
            .SelectMany(step => step.Outputs)
            .Select(output => output.Reason)
            .ToImmutableArray();
    }
}
