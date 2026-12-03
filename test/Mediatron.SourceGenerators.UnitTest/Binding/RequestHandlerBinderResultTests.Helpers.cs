using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class RequestHandlerBinderResultTests
{
    private static RequestHandlerBinderPair CreatePair(
        string implementationType = "Handler")
    {
        RequestDescriptor request = new(
            "Request",
            "Response",
            "Identity");

        RequestHandlerDescriptor handler = new(
            "Service",
            implementationType,
            "Identity");

        return new RequestHandlerBinderPair(request, handler);
    }

    private static Diagnostic CreateMissingHandlerDiagnostic(
        string requestType = "Request")
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.MissingRequestHandler,
            Location.None,
            requestType);
    }
}
