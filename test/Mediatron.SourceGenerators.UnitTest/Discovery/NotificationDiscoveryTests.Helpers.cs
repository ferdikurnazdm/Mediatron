using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class NotificationDiscoveryTests
{
    private static NotificationDiscoveryResult DiscoverSingle(string source)
        => Discover(source).Single();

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
        public List<NotificationDiscoveryResult> Results { get; }
            = [];

        public List<NotificationDescriptor> Descriptors { get; }
            = [];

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
