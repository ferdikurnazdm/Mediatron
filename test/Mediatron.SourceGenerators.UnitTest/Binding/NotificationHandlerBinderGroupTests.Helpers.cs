using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class NotificationHandlerBinderGroupTests
{
    private static NotificationDescriptor CreateNotification(
        string notificationType = "Notification",
        string serviceIdentity = "Identity")
    {
        return new NotificationDescriptor(
            notificationType,
            serviceIdentity);
    }

    private static NotificationHandlerDescriptor CreateHandler(
        string implementationType = "Handler")
    {
        return new NotificationHandlerDescriptor(
            "Service",
            implementationType,
            "Identity");
    }

    private static NotificationHandlerBinderGroup CreateGroup()
    {
        return new NotificationHandlerBinderGroup(
            CreateNotification(),
            ImmutableArray.Create(CreateHandler()));
    }
}
