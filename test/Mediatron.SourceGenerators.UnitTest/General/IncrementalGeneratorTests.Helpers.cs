using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.General;

public sealed partial class IncrementalGeneratorTests
{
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

    private static void AssertSourceUnchanged(
        GeneratorDriverRunResult first,
        GeneratorDriverRunResult second,
        string hint)
    {
        string firstSource = GeneratedCompilationFactory
            .GetSource(first, hint);

        string secondSource = GeneratedCompilationFactory
            .GetSource(second, hint);

        _ = secondSource.Should().Be(firstSource);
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

    private static (GeneratorDriverRunResult First, GeneratorDriverRunResult Second) RunEdit(
        string changed)
    {
        CSharpCompilation compilation = GeneratedCompilationFactory.Create(
            GeneratedTestSources.Application);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(
                compilation,
                TestContext.Current.CancellationToken);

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
}
