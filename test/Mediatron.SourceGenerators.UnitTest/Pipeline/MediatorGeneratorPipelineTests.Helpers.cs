using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineTests
{
    private static GeneratorDriverRunResult Generate(string source)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        CSharpCompilation compilation =
            DiscoveryCompilationFactory.Create(source, "Application.cs");

        ImmutableArray<Diagnostic> compilationErrors = compilation
            .GetDiagnostics(cancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToImmutableArray();

        _ = compilationErrors.Should().BeEmpty();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            new MediatorGenerator().AsSourceGenerator());

        driver = driver.RunGenerators(compilation, cancellationToken);

        return driver.GetRunResult();
    }

    private static string GetCombinedSource(GeneratorDriverRunResult result)
    {
        return string.Join(
            "\n",
            result.Results
                .SelectMany(result => result.GeneratedSources)
                .Select(source => source.SourceText.ToString()));
    }
}
