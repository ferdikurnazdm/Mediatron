using Mediatron.SourceGenerators.Emitters;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest.Emitters;

public sealed partial class RequestEmitterTests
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
        RequestDescriptor request = new(
            "global::Application.Query",
            responseType,
            "Identity");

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

        _ = methods.Should().OnlyContain(method =>
            method.ReturnType.ToString() == expectedReturnType);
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
        RequestDescriptor request = new(
            "global::Application.GetProduct.Query",
            "int",
            "Identity");

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        _ = source.Should().Contain(
            "global::Application.GetProduct.Query request,");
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
        RequestDescriptor request = new(
            "global::Application.Command",
            null,
            "Identity");

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        string compact = string.Concat(source
            .Where(character => !char.IsWhiteSpace(character)));

        _ = compact.Should().Contain(
            "global::Mediatron.IRequestHandler<global::Application.Command>");
    }

    [Fact]
    public void Emit_WhenRequestHasResponse_EmitsTwoArgumentHandlerContract()
    {
        // Arrange
        RequestDescriptor request = CreateRequest();

        // Act
        string source = RequestEmitter.Emit(request);

        // Assert
        string compact = string.Concat(source
            .Where(character => !char.IsWhiteSpace(character)));

        _ = compact.Should().Contain(
            "global::Mediatron.IRequestHandler<global::Application.Query,int>");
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

        RequestDescriptor second = new(
            first.RequestType,
            first.ResponseType,
            "OtherIdentity");

        // Act
        string firstSource = RequestEmitter.Emit(first);

        string secondSource = RequestEmitter.Emit(second);

        // Assert
        _ = firstSource.Should().Be(secondSource);
    }


    [Fact]
    public void Emit_WithoutBehaviorsForVoidRequest_GeneratesDirectHandlerInvocation()
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.ProductDeleteCommand",
            null,
            "ProductDeleteCommand");

        // Act
        string source = RequestEmitter.Emit(request, false);

        // Assert
        _ = source.Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Once());

        _ = source.Should().NotContain("PipelineExecutor");
    }

    [Fact]
    public void Emit_WithoutBehaviorsForResponseRequest_GeneratesDirectHandlerInvocation()
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.ProductCreateCommand",
            "int",
            "ProductCreateCommand");

        // Act
        string source = RequestEmitter.Emit(request, false);

        // Assert
        _ = source.Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Once());

        _ = source.Should().NotContain("PipelineExecutor");
    }

    [Fact]
    public void Emit_WithBehaviorsForVoidRequest_GeneratesPipelineExecutorInvocation()
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.ProductDeleteCommand",
            null,
            "ProductDeleteCommand");

        // Act
        string source = RequestEmitter.Emit(request, true);

        // Assert
        _ = source.Should().Contain(
            "return global::Mediatron.PipelineExecutor.ExecuteAsync(",
            Exactly.Once());

        _ = source.Should().NotContain(
            "return handler.Handle(request, cancellationToken);");
    }

    [Fact]
    public void Emit_WithBehaviorsForResponseRequest_GeneratesPipelineExecutorInvocation()
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.ProductCreateCommand",
            "int",
            "ProductCreateCommand");

        // Act
        string source = RequestEmitter.Emit(request, true);

        // Assert
        _ = source.Should().Contain(
            "return global::Mediatron.PipelineExecutor.ExecuteAsync(",
            Exactly.Once());

        _ = source.Should().NotContain(
            "return handler.Handle(request, cancellationToken);");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("int")]
    public void Emit_WithExistingOverload_GeneratesSameSourceAsDisabledPipeline(string? responseType)
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        // Act
        string existingSource = RequestEmitter.Emit(request);

        string newSource = RequestEmitter.Emit(request, false);

        // Assert
        _ = newSource.Should().Be(existingSource);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("int")]
    public void Emit_WithBehaviors_PassesRequiredArgumentsToPipelineExecutor(string? responseType)
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        const string expected = """
                return global::Mediatron.PipelineExecutor.ExecuteAsync(
                    _serviceProvider,
                    request,
                    handler,
                    cancellationToken);
        """;

        // Act
        string source = RequestEmitter.Emit(request, true);

        // Assert
        _ = source.ReplaceLineEndings("\n").Should()
            .Contain(expected.ReplaceLineEndings("\n"));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(null, true)]
    [InlineData("int", false)]
    [InlineData("int", true)]
    public void Emit_WithPipelineConfiguration_PreservesHandlerResolution(
        string? responseType,
        bool hasBehaviors)
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        // Act
        string source = RequestEmitter.Emit(request, hasBehaviors);

        // Assert
        _ = source.Should().Contain(
            "ResolveHandler<",
            Exactly.Once());

        _ = source.Should().Contain(
            "global::Mediatron.IRequestHandler<",
            Exactly.Twice());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("int")]
    public void Emit_WithBehaviors_PreservesMediatorInterface(string? responseType)
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        const string implementationMarker = "public sealed partial class Mediator";

        // Act
        string directSource = RequestEmitter.Emit(request, false);

        string pipelineSource = RequestEmitter.Emit(request, true);

        // Assert
        int directImplementationIndex = directSource.IndexOf(
            implementationMarker,
            StringComparison.Ordinal);

        int pipelineImplementationIndex = pipelineSource.IndexOf(
            implementationMarker,
            StringComparison.Ordinal);

        _ = directImplementationIndex.Should().BeGreaterThanOrEqualTo(0);

        _ = pipelineImplementationIndex.Should().BeGreaterThanOrEqualTo(0);

        string directInterface = directSource[..directImplementationIndex];

        string pipelineInterface = pipelineSource[..pipelineImplementationIndex];

        _ = pipelineInterface.Should().Be(directInterface);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(null, true)]
    [InlineData("int", false)]
    [InlineData("int", true)]
    public void Emit_WithPipelineConfiguration_DoesNotGenerateAsyncStateMachine(
        string? responseType,
        bool hasBehaviors)
    {
        // Arrange
        RequestDescriptor request = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        // Act
        string source = RequestEmitter.Emit(request, hasBehaviors);

        // Assert
        _ = source.Should().NotContain("public async ");

        _ = source.Should().NotContain("await ");
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(null, true)]
    [InlineData("int", false)]
    [InlineData("int", true)]
    public void Emit_WithEquivalentRequests_GeneratesDeterministicSource(
        string? responseType,
        bool hasBehaviors)
    {
        // Arrange
        RequestDescriptor first = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        RequestDescriptor second = new(
            "global::Application.TestRequest",
            responseType,
            "TestRequest");

        // Act
        string firstSource = RequestEmitter.Emit(first, hasBehaviors);

        string secondSource = RequestEmitter.Emit(second, hasBehaviors);

        // Assert
        _ = firstSource.Should().Be(secondSource);
    }
}
