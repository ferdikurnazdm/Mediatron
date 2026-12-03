namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class BehaviorDiscoveryResultTests
{
    private static Diagnostic CreateDiagnostic(string behaviorName)
    {
        return Diagnostic.Create(
            TestDiagnosticDescriptor,
            Location.None,
            behaviorName);
    }
}
