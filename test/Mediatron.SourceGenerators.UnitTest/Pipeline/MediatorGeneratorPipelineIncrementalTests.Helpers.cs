using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineIncrementalTests
{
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

    private static CSharpGeneratorDriver CreateDriver()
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

    private static void AssertHasBehaviorsUnchanged(GeneratorDriverRunResult result)
        => AssertStepUnchanged(result, "HasBehaviors");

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
