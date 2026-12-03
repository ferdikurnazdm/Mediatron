namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed partial class BehaviorDescriptorTests
{
    private const string ClosedServiceType =
        "global::Mediatron.IPipelineBehavior<global::Application.ProductCreateCommand, int>";

    private const string ClosedImplementationType =
        "global::Application.ProductCreateBehavior";

    private const string OpenServiceType =
        "global::Mediatron.IPipelineBehavior<,>";

    private const string OpenImplementationType =
        "global::Application.LoggingBehavior<,>";
}
