using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class NotificationHandlerBinderTests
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
        string implementationType = "Handler",
        string serviceIdentity = "Identity",
        string serviceType = "INotificationHandler<Notification>")
    {
        return new NotificationHandlerDescriptor(
            serviceType,
            implementationType,
            serviceIdentity);
    }
}
