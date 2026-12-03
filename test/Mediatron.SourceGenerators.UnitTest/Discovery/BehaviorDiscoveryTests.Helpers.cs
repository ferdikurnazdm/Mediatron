using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class BehaviorDiscoveryTests
{
    private static ImmutableArray<BehaviorDiscoveryResult> Discover(string source)
    {
        CancellationToken cancellationToken =
            TestContext.Current.CancellationToken;

        CSharpCompilation compilation =
            DiscoveryCompilationFactory.Create(source, "Behavior.cs");

        ImmutableArray<Diagnostic> compilationErrors = compilation
            .GetDiagnostics(cancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToImmutableArray();

        _ = compilationErrors.Should().BeEmpty();

        BehaviorDiscoveryTestGenerator generator =
            new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        _ = driver.RunGenerators(compilation, cancellationToken);

        return generator.Results;
    }

    private sealed class BehaviorDiscoveryTestGenerator : IIncrementalGenerator
    {
        public ImmutableArray<BehaviorDiscoveryResult> Results { get; private set; }
            = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<BehaviorDiscoveryResult> behaviors = context.SyntaxProvider
                .CreateSyntaxProvider(
                    static (node, _) => node is TypeDeclarationSyntax,
                    BehaviorDiscovery.Discover)
                .Where(static result => result != null)
                .Select(static (result, _) => result!);

            context.RegisterSourceOutput(
                behaviors.Collect(),
                (_, results) => Results = results);
        }
    }
}
