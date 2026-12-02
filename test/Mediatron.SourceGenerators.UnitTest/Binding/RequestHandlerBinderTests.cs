
using FluentAssertions;

using Mediatron.SourceGenerators.Binding;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators.UnitTest.Binding;

public sealed class RequestHandlerBinderTests
{
    [Fact]
    public void Bind_WhenVoidRequestHasMatchingHandler_ReturnsSuccessfulResult()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(responseType: null);

        RequestHandlerDescriptor handler = CreateHandler(
            serviceType: "IRequestHandler<Request>");

        RequestHandlerLookup lookup = new(new[] { handler });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();

        _ = result.Pair!.Request.Should().BeSameAs(request);
        _ = result.Pair.Handler.Should().BeSameAs(handler);
    }

    [Fact]
    public void Bind_WhenResponseRequestHasMatchingHandler_ReturnsSuccessfulResult()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(responseType: "int");

        RequestHandlerDescriptor handler = CreateHandler(
            serviceType: "IRequestHandler<Request, int>");

        RequestHandlerLookup lookup = new(new[] { handler });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();

        _ = result.Pair!.Request.Should().BeSameAs(request);
        _ = result.Pair.Handler.Should().BeSameAs(handler);
    }

    [Fact]
    public void Bind_WhenHandlerLookupIsEmpty_ReportsMED007()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerLookup lookup = new(Array.Empty<RequestHandlerDescriptor>());

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED007");
    }

    [Fact]
    public void Bind_WhenNoHandlerHasMatchingServiceIdentity_ReportsMED007()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor handler = CreateHandler(
            serviceIdentity: "DifferentIdentity");

        RequestHandlerLookup lookup = new(new[] { handler });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED007");
    }

    [Fact]
    public void Bind_WhenHandlerIdentityDiffersOnlyByCase_ReportsMED007()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(
            serviceIdentity: "Identity");

        RequestHandlerDescriptor handler = CreateHandler(
            serviceIdentity: "identity");

        RequestHandlerLookup lookup = new(new[] { handler });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED007");
    }

    [Fact]
    public void Bind_WhenMissingHandlerDiagnosticIsReported_ContainsRequestType()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(
            requestType: "global::Application.ProductQuery");

        RequestHandlerLookup lookup = new(Array.Empty<RequestHandlerDescriptor>());

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED007");

        _ = result.Diagnostic!.GetMessage().Should()
            .Be("No handler found for request 'global::Application.ProductQuery'");
    }

    [Fact]
    public void Bind_WhenMissingHandlerDiagnosticIsReported_PreservesSourceLocation()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerLookup lookup = new(Array.Empty<RequestHandlerDescriptor>());

        Location location = CreateLocation();

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            location);

        // Assert
        AssertDiagnostic(result, "MED007");

        _ = result.Diagnostic!.Location.Should().Be(location);
    }

    [Fact]
    public void Bind_WhenMultipleHandlersMatch_ReportsMED008()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor first = CreateHandler("FirstHandler");
        RequestHandlerDescriptor second = CreateHandler("SecondHandler");

        RequestHandlerLookup lookup = new(new[] { first, second });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED008");
    }

    [Fact]
    public void Bind_WhenThreeHandlersMatch_ReportsMED008()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor first = CreateHandler("FirstHandler");
        RequestHandlerDescriptor second = CreateHandler("SecondHandler");
        RequestHandlerDescriptor third = CreateHandler("ThirdHandler");

        RequestHandlerLookup lookup = new(new[] { first, second, third });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED008");
    }

    [Fact]
    public void Bind_WhenMultipleHandlersDiagnosticIsReported_ContainsRequestAndHandlerTypes()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(
            requestType: "global::Application.ProductQuery");

        RequestHandlerDescriptor first = CreateHandler(
            "global::Application.FirstHandler");

        RequestHandlerDescriptor second = CreateHandler(
            "global::Application.SecondHandler");

        RequestHandlerLookup lookup = new(new[] { first, second });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED008");

        string message = result.Diagnostic!.GetMessage();

        _ = message.Should().Contain(request.RequestType);
        _ = message.Should().Contain(first.ImplementationType);
        _ = message.Should().Contain(second.ImplementationType);
    }

    [Fact]
    public void Bind_WhenMultipleHandlersAreUnordered_ReportsHandlersInDeterministicOrder()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor first = CreateHandler("FirstHandler");
        RequestHandlerDescriptor second = CreateHandler("SecondHandler");
        RequestHandlerDescriptor third = CreateHandler("ThirdHandler");

        RequestHandlerLookup lookup = new(new[] { third, second, first });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        AssertDiagnostic(result, "MED008");

        _ = result.Diagnostic!.GetMessage().Should()
            .Be("Multiple handlers found for request 'Request': FirstHandler, SecondHandler, ThirdHandler");
    }

    [Fact]
    public void Bind_WhenMultipleHandlersDiagnosticIsReported_PreservesSourceLocation()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor first = CreateHandler("FirstHandler");
        RequestHandlerDescriptor second = CreateHandler("SecondHandler");

        RequestHandlerLookup lookup = new(new[] { first, second });

        Location location = CreateLocation();

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            location);

        // Assert
        AssertDiagnostic(result, "MED008");

        _ = result.Diagnostic!.Location.Should().Be(location);
    }

    [Fact]
    public void Bind_WhenEquivalentHandlersAreDuplicated_ReturnsSuccessfulResult()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor first = CreateHandler();
        RequestHandlerDescriptor second = CreateHandler();

        RequestHandlerLookup lookup = new(new[] { first, second });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();

        _ = result.Pair!.Handler.Should().Be(first);
    }

    [Fact]
    public void Bind_WhenLookupContainsUnrelatedHandlers_ReturnsOnlyMatchingHandler()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor matchingHandler = CreateHandler("MatchingHandler");

        RequestHandlerDescriptor unrelatedHandler = CreateHandler(
            "UnrelatedHandler",
            "UnrelatedIdentity");

        RequestHandlerLookup lookup = new(new[]
        {
            unrelatedHandler,
            matchingHandler
        });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();

        _ = result.Pair!.Handler.Should().BeSameAs(matchingHandler);
    }

    [Fact]
    public void Bind_WhenMultipleHandlersHaveUnrelatedIdentities_DoesNotReportMED008()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerDescriptor matchingHandler = CreateHandler("MatchingHandler");

        RequestHandlerDescriptor firstUnrelatedHandler = CreateHandler(
            "FirstUnrelatedHandler",
            "UnrelatedIdentity");

        RequestHandlerDescriptor secondUnrelatedHandler = CreateHandler(
            "SecondUnrelatedHandler",
            "UnrelatedIdentity");

        RequestHandlerLookup lookup = new(new[]
        {
            matchingHandler,
            firstUnrelatedHandler,
            secondUnrelatedHandler
        });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();
        _ = result.Pair!.Handler.Should().BeSameAs(matchingHandler);
    }

    [Fact]
    public void Bind_WhenServiceIdentityMatchesDespiteDifferentDisplay_ReturnsSuccessfulResult()
    {
        // Arrange
        RequestDescriptor request = CreateRequest(responseType: "string?");

        RequestHandlerDescriptor handler = CreateHandler(
            serviceType: "IRequestHandler<Request, string>");

        RequestHandlerLookup lookup = new(new[] { handler });

        // Act
        RequestHandlerBinderResult result = RequestHandlerBinder.Bind(
            request,
            lookup,
            Location.None);

        // Assert
        _ = result.Diagnostic.Should().BeNull();
        _ = result.Pair.Should().NotBeNull();
        _ = result.Pair!.Request.ResponseType.Should().Be("string?");
        _ = result.Pair.Handler.Should().BeSameAs(handler);
    }

    [Fact]
    public void Bind_WhenSameImplementationHandlesDifferentRequests_ReturnsCorrectPairForEachRequest()
    {
        // Arrange
        RequestDescriptor firstRequest = CreateRequest(
            "FirstRequest",
            "int",
            "FirstIdentity");

        RequestDescriptor secondRequest = CreateRequest(
            "SecondRequest",
            null,
            "SecondIdentity");

        RequestHandlerDescriptor firstHandler = CreateHandler(
            "SharedHandler",
            "FirstIdentity",
            "IRequestHandler<FirstRequest, int>");

        RequestHandlerDescriptor secondHandler = CreateHandler(
            "SharedHandler",
            "SecondIdentity",
            "IRequestHandler<SecondRequest>");

        RequestHandlerLookup lookup = new(new[] { firstHandler, secondHandler });

        // Act
        RequestHandlerBinderResult first = RequestHandlerBinder.Bind(
            firstRequest,
            lookup,
            Location.None);

        RequestHandlerBinderResult second = RequestHandlerBinder.Bind(
            secondRequest,
            lookup,
            Location.None);

        // Assert
        _ = first.Diagnostic.Should().BeNull();
        _ = second.Diagnostic.Should().BeNull();

        _ = first.Pair.Should().NotBeNull();
        _ = second.Pair.Should().NotBeNull();

        _ = first.Pair!.Handler.Should().BeSameAs(firstHandler);
        _ = second.Pair!.Handler.Should().BeSameAs(secondHandler);
    }

    [Fact]
    public void Bind_WhenOnlySourceLocationChanges_ReturnsEquivalentSuccessfulResults()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerLookup lookup = new(new[] { CreateHandler() });

        Location firstLocation = CreateLocation(startLine: 1);
        Location secondLocation = CreateLocation(startLine: 5);

        // Act
        RequestHandlerBinderResult first = RequestHandlerBinder.Bind(
            request,
            lookup,
            firstLocation);

        RequestHandlerBinderResult second = RequestHandlerBinder.Bind(
            request,
            lookup,
            secondLocation);

        // Assert
        _ = first.Diagnostic.Should().BeNull();
        _ = second.Diagnostic.Should().BeNull();

        _ = first.Equals(second).Should().BeTrue();
        _ = first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void Bind_WhenMissingHandlerLocationChanges_ReturnsDifferentDiagnosticResults()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerLookup lookup = new(Array.Empty<RequestHandlerDescriptor>());

        Location firstLocation = CreateLocation(startLine: 1);
        Location secondLocation = CreateLocation(startLine: 5);

        // Act
        RequestHandlerBinderResult first = RequestHandlerBinder.Bind(
            request,
            lookup,
            firstLocation);

        RequestHandlerBinderResult second = RequestHandlerBinder.Bind(
            request,
            lookup,
            secondLocation);

        // Assert
        AssertDiagnostic(first, "MED007");
        AssertDiagnostic(second, "MED007");

        _ = first.Equals(second).Should().BeFalse();

        _ = first.Diagnostic!.Location.Should().Be(firstLocation);
        _ = second.Diagnostic!.Location.Should().Be(secondLocation);
    }

    [Fact]
    public void Bind_WhenHandlerImplementationChanges_ReturnsDifferentSuccessfulResults()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        RequestHandlerLookup firstLookup = new(new[]
        {
            CreateHandler("FirstHandler")
        });

        RequestHandlerLookup secondLookup = new(new[]
        {
            CreateHandler("SecondHandler")
        });

        // Act
        RequestHandlerBinderResult first = RequestHandlerBinder.Bind(
            request,
            firstLookup,
            Location.None);

        RequestHandlerBinderResult second = RequestHandlerBinder.Bind(
            request,
            secondLookup,
            Location.None);

        // Assert
        _ = first.Diagnostic.Should().BeNull();
        _ = second.Diagnostic.Should().BeNull();

        _ = first.Equals(second).Should().BeFalse();
    }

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
