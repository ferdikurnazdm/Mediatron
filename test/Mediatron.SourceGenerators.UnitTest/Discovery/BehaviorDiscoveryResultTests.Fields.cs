using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class BehaviorDiscoveryResultTests
{
    private static readonly BehaviorDescriptor FirstBehavior = new(
        "global::Mediatron.IPipelineBehavior<global::Application.ProductCreateCommand>",
        "global::Application.ProductCreateBehavior",
        false);

    private static readonly BehaviorDescriptor SecondBehavior = new(
        "global::Mediatron.IPipelineBehavior<,>",
        "global::Application.LoggingBehavior<,>",
        true);

#pragma warning disable RS2008 // Test-only diagnostic does not require release tracking.

    private static readonly DiagnosticDescriptor TestDiagnosticDescriptor = new(
        "MED999",
        "Test diagnostic",
        "Invalid pipeline behavior '{0}'",
        "Mediatron.SourceGenerators",
        DiagnosticSeverity.Error,
        true);

#pragma warning restore RS2008
}
