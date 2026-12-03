using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed partial class NotificationHandlerLookupTests
{
    private static NotificationHandlerDescriptor CreateHandler(
        string implementationType = "Handler",
        string serviceIdentity = "Identity",
        string serviceType = "Service")
    {
        return new NotificationHandlerDescriptor(
            serviceType,
            implementationType,
            serviceIdentity);
    }
}
