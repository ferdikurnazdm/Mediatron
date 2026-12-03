namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class NotificationHandlerDiscoveryTests
{
    private static readonly string[] _expectedServiceTypes = new[]
    {
        "global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>",
        "global::Mediatron.INotificationHandler<global::Application.ProductDeletedEvent>"
    };

    private static readonly string[] _expectedImplementationType = new[]
    {
        "global::Application.FirstHandler",
        "global::Application.SecondHandler"
    };
}
