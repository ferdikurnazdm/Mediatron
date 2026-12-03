using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Emitters;

public sealed partial class DependencyInjectionEmitterTests
{
    private static NotificationHandlerDescriptor CreateNotificationHandler(
        string implementationType = "global::Application.ProductCreatedHandler")
    {
        return new NotificationHandlerDescriptor(
            "global::Mediatron.INotificationHandler<global::Application.ProductCreatedEvent>",
            implementationType,
            "NotificationIdentity");
    }

    private static NotificationHandlerBinderGroup CreateNotificationGroup(
        params NotificationHandlerDescriptor[] handlers)
    {
        NotificationDescriptor notification = new(
            "global::Application.ProductCreatedEvent",
            "NotificationIdentity");

        return new NotificationHandlerBinderGroup(
            notification,
            handlers.ToImmutableArray());
    }

}
