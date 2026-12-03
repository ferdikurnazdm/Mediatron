using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class RequestHandlerBinderTests
{
    private static RequestDescriptor CreateRequest(
        string requestType = "Request",
        string? responseType = "int",
        string serviceIdentity = "Identity")
    {
        return new RequestDescriptor(
            requestType,
            responseType,
            serviceIdentity);
    }

    private static RequestHandlerDescriptor CreateHandler(
        string implementationType = "Handler",
        string serviceIdentity = "Identity",
        string serviceType = "IRequestHandler<Request, int>")
    {
        return new RequestHandlerDescriptor(
            serviceType,
            implementationType,
            serviceIdentity);
    }

    private static Location CreateLocation(
        string filePath = "Request.cs",
        int startLine = 0)
    {
        TextSpan textSpan = new(startLine * 20, 7);

        LinePositionSpan lineSpan = new(
            new LinePosition(startLine, 0),
            new LinePosition(startLine, 7));

        return Location.Create(
            filePath,
            textSpan,
            lineSpan);
    }

    private static void AssertDiagnostic(
        RequestHandlerBinderResult result,
        string diagnosticId)
    {
        _ = result.Pair.Should().BeNull();

        _ = result.Diagnostic.Should().NotBeNull();

        _ = result.Diagnostic!.Id.Should().Be(diagnosticId);

        _ = result.Diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }
}
