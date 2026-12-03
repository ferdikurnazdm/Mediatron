using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class NotificationDiscoveryResultTests
{
    private static NotificationDescriptor CreateNotification(
        string notificationType = "Notification",
        string serviceIdentity = "Identity")
    {
        return new NotificationDescriptor(
            notificationType,
            serviceIdentity);
    }

    private static Diagnostic CreateDiagnostic(
        string notificationType = "Notification",
        Location? location = null)
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.NonPublicNotification,
            location ?? Location.None,
            notificationType);
    }

    private static Location CreateLocation(
        string filePath = "Notification.cs",
        int startLine = 0)
    {
        TextSpan textSpan = new(startLine * 20, 12);

        LinePositionSpan lineSpan = new(
            new LinePosition(startLine, 0),
            new LinePosition(startLine, 12));

        return Location.Create(
            filePath,
            textSpan,
            lineSpan);
    }
}
