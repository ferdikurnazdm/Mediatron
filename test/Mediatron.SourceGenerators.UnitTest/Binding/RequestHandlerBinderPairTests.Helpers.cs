using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class RequestHandlerBinderPairTests
{
    private static RequestDescriptor CreateRequest()
    {
        return new RequestDescriptor(
            "Request",
            "Response",
            "Identity");
    }

    private static RequestHandlerDescriptor CreateHandler()
    {
        return new RequestHandlerDescriptor(
            "Service",
            "Handler",
            "Identity");
    }

    private static RequestHandlerBinderPair CreatePair()
    {
        return new RequestHandlerBinderPair(
            CreateRequest(),
            CreateHandler());
    }
}
