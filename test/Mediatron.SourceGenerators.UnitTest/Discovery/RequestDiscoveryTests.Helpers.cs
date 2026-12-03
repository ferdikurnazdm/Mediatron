using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class RequestDiscoveryTests
{
    private static void AssertDiagnostic(
        RequestDiscoveryResult result,
        string diagnosticId,
        DiagnosticSeverity severity)
    {
        _ = result.Request.Should().BeNull();

        _ = result.Diagnostic.Should().NotBeNull();

        _ = result.Diagnostic!.Id.Should().Be(diagnosticId);

        _ = result.Diagnostic.Severity.Should().Be(severity);
    }

    private static RequestDiscoveryResult DiscoverSingle(string source) => Discover(source).Single();

    private static ImmutableArray<RequestDiscoveryResult> Discover(string source)
    {
        CSharpCompilation compilation =
            DiscoveryCompilationFactory.Create(source, "Request.cs");

        RequestDiscoveryTestGenerator generator =
            new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(compilation);

        GeneratorDriverRunResult runResult = driver.GetRunResult();

        _ = runResult.Results.Should().ContainSingle();

        _ = runResult.Results[0].Exception.Should().BeNull();

        return generator.Results.ToImmutableArray();
    }

    private sealed class RequestDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<RequestDiscoveryResult> Results { get; } =
            [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<RequestDiscoveryResult?> results = context.SyntaxProvider
                .CreateSyntaxProvider(
                    RequestDiscovery.IsCandidate,
                    RequestDiscovery.DiscoverWithDiagnostics);

            context.RegisterSourceOutput(
                results,
                (_, result) =>
                {
                    if (result is not null)
                    {
                        Results.Add(result);
                    }
                });
        }
    }
}
