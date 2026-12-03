using Mediatron.SourceGenerators.Diagnostics;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed partial class RequestDiscoveryResultTests
{
    private static RequestDescriptor CreateRequest(
        string requestType = "Request")
    {
        return new RequestDescriptor(
            requestType,
            "Response",
            "Identity");
    }

    private static Diagnostic CreateDiagnostic(
        Location location,
        string requestType = "Request")
    {
        return Diagnostic.Create(
            DiagnosticDescriptors.NonPublicRequest,
            location,
            requestType);
    }

    private static Location CreateLocation(
        string filePath = "Request.cs",
        int startLine = 0)
    {
        TextSpan textSpan = new(startLine * 20, 7);

        LinePosition startPosition = new(startLine, 0);
        LinePosition endPosition = new(startLine, 7);

        LinePositionSpan linePositionSpan = new(
            startPosition,
            endPosition);

        return Location.Create(
            filePath,
            textSpan,
            linePositionSpan);
    }
}
