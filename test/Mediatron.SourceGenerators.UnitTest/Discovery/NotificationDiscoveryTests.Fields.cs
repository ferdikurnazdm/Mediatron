namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class NotificationDiscoveryTests
{
    private static readonly string[] ExpectedNotificationTypes =
    [
        "global::Application.ProductCreatedEvent",
            "global::Application.ProductUpdatedEvent",
            "global::Application.ProductDeletedEvent"
    ];
}
