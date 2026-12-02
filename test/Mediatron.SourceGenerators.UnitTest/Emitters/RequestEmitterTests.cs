using FluentAssertions;

using Mediatron.SourceGenerators.Emitters;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest.Emitters;

public sealed class RequestEmitterTests
{
    [Theory]
    [InlineData(null, "global::System.Threading.Tasks.Task")]
    [InlineData("int", "global::System.Threading.Tasks.Task<int>")]
    [InlineData("string?", "global::System.Threading.Tasks.Task<string?>")]
    [InlineData("global::Application.GetProduct.Response",
        "global::System.Threading.Tasks.Task<global::Application.GetProduct.Response>")]
    [InlineData("global::System.Collections.Generic.List<string?>",
        "global::System.Threading.Tasks.Task<global::System.Collections.Generic.List<string?>>")]
    public void Emit_WhenRequestHasSpecifiedResponse_EmitsMatchingMethodReturnTypes(
        string? responseType, string expectedReturnType)
    {
        // Arrange
        RequestDescriptor request = new("global::Application.Query", responseType, "Identity");

        // Act
        string source = RequestEmitter.Emit(request);
        MethodDeclarationSyntax[] methods = CSharpSyntaxTree.ParseText(
            source, cancellationToken:
            TestContext.Current.CancellationToken)
            .GetRoot(
                TestContext.Current.CancellationToken)
            .DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .ToArray();

        // Assert
        _ = methods.Should().HaveCount(2);
        _ = methods.Should().OnlyContain(method => method.ReturnType.ToString() == expectedReturnType);
    }

    [Fact]
    public void Emit_WhenCalled_EmitsBothPartialDeclarationsInSameSource()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        _ = source.Should().Contain("public partial interface IMediator");
        _ = source.Should().Contain("public sealed partial class Mediator");
    }

    [Fact]
    public void Emit_WhenRequestIsNested_PreservesQualifiedRequestType()
    {
        // Arrange
        RequestDescriptor request = new("global::Application.GetProduct.Query", "int", "Identity");

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        _ = source.Should().Contain("global::Application.GetProduct.Query request,");
    }

    [Fact]
    public void Emit_WhenCalled_ForwardsRequestAndCancellationToken()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        _ = source.Should().Contain("CancellationToken cancellationToken = default");
        _ = source.Should().Contain("return handler.Handle(request, cancellationToken);");
        _ = source.Should().Contain("ResolveHandler<");
        _ = source.Should().NotContain("GetRequiredService<");
    }

    [Fact]
    public void Emit_WhenRequestHasNoResponse_EmitsSingleArgumentHandlerContract()
    {
        // Arrange
        RequestDescriptor request = new("global::Application.Command", null, "Identity");

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        string compact = string.Concat(source.Where(character => !char.IsWhiteSpace(character)));
        _ = compact.Should().Contain("global::Mediatron.IRequestHandler<global::Application.Command>");
    }

    [Fact]
    public void Emit_WhenRequestHasResponse_EmitsTwoArgumentHandlerContract()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        string compact = string.Concat(source.Where(character => !char.IsWhiteSpace(character)));
        _ = compact.Should().Contain("global::Mediatron.IRequestHandler<global::Application.Query,int>");
    }

    [Fact]
    public void Emit_WhenCalled_EmitsMethodDocumentation()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        _ = source.Should().Contain("/// <summary>");
        _ = source.Should().Contain("/// <param name=\"request\">");
        _ = source.Should().Contain("/// <param name=\"cancellationToken\">");
        _ = source.Should().Contain("/// <returns>");
        _ = source.Should().Contain("/// <inheritdoc />");
    }

    [Fact]
    public void Emit_WhenOnlyServiceIdentityChanges_ReturnsIdenticalSource()
    {
        // Arrange
        RequestDescriptor first = CreateRequest();
        RequestDescriptor second = new(first.RequestType, first.ResponseType, "OtherIdentity");

        // Act
        string firstSource = RequestEmitter.Emit(first);
        string secondSource = RequestEmitter.Emit(second);

        // Assert
        _ = firstSource.Should().Be(secondSource);
    }

    private static RequestDescriptor CreateRequest() => new("global::Application.Query", "int", "Identity");
}
