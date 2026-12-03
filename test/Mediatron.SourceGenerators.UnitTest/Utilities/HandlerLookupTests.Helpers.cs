using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed partial class HandlerLookupTests
{
    private static RequestHandlerDescriptor CreateHandler(
        string implementationType = "Handler",
        string serviceIdentity = "Identity",
        string serviceType = "Service")
    {
        return new RequestHandlerDescriptor(
            serviceType,
            implementationType,
            serviceIdentity);
    }
}
