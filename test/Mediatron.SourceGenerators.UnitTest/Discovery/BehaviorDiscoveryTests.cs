
using System.Collections.Immutable;

using FluentAssertions;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed class BehaviorDiscoveryTests
{
    [Fact]
    public void Discover_WithClosedVoidBehavior_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            public sealed record ProductCreateCommand : IRequest;

            internal sealed class ProductCreateBehavior
                : IPipelineBehavior<ProductCreateCommand>
            {
                public Task Handle(
                    ProductCreateCommand request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ServiceType.Should().Be(
            "global::Mediatron.IPipelineBehavior<global::Application.ProductCreateCommand>");

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.ProductCreateBehavior");

        _ = descriptor.IsOpenGeneric.Should().BeFalse();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithClosedResponseBehavior_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            public sealed record ProductCreateCommand : IRequest<int>;

            internal sealed class ProductCreateBehavior
                : IPipelineBehavior<ProductCreateCommand, int>
            {
                public Task<int> Handle(
                    ProductCreateCommand request,
                    RequestHandlerDelegate<int> next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ServiceType.Should().Be(
            "global::Mediatron.IPipelineBehavior<global::Application.ProductCreateCommand, int>");

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.ProductCreateBehavior");

        _ = descriptor.IsOpenGeneric.Should().BeFalse();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithOpenVoidBehavior_ReturnsOpenGenericDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal sealed class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ServiceType.Should().Be(
            "global::Mediatron.IPipelineBehavior<>");

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.LoggingBehavior<>");

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithOpenResponseBehavior_ReturnsOpenGenericDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal sealed class LoggingBehavior<TRequest, TResponse>
                : IPipelineBehavior<TRequest, TResponse>
                where TRequest : IRequest<TResponse>
            {
                public Task<TResponse> Handle(
                    TRequest request,
                    RequestHandlerDelegate<TResponse> next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ServiceType.Should().Be(
            "global::Mediatron.IPipelineBehavior<,>");

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.LoggingBehavior<,>");

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithMultipleBehaviorInterfaces_ReturnsMultipleDescriptors()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            public sealed record CreateCommand : IRequest<int>;

            public sealed record DeleteCommand : IRequest;

            internal sealed class ProductBehavior :
                IPipelineBehavior<CreateCommand, int>,
                IPipelineBehavior<DeleteCommand>
            {
                public Task<int> Handle(
                    CreateCommand request,
                    RequestHandlerDelegate<int> next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }

                public Task Handle(
                    DeleteCommand request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().HaveCount(2);

        _ = result.Behaviors.Should().ContainSingle(behavior =>
            behavior.ServiceType ==
            "global::Mediatron.IPipelineBehavior<global::Application.CreateCommand, int>");

        _ = result.Behaviors.Should().ContainSingle(behavior =>
            behavior.ServiceType ==
            "global::Mediatron.IPipelineBehavior<global::Application.DeleteCommand>");

        _ = result.Behaviors.Should().OnlyContain(behavior =>
            behavior.ImplementationType == "global::Application.ProductBehavior");

        _ = result.Behaviors.Should().OnlyContain(behavior => !behavior.IsOpenGeneric);

        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Theory]
    [InlineData("public")]
    [InlineData("internal")]
    public void Discover_WithAccessibleBehavior_ReturnsDescriptor(string accessibility)
    {
        // Arrange
        string source = $$"""
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            {{accessibility}} sealed class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().ContainSingle();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithAccessibleNestedBehavior_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal static class BehaviorContainer
            {
                internal sealed class LoggingBehavior<TRequest>
                    : IPipelineBehavior<TRequest>
                    where TRequest : IRequest
                {
                    public Task Handle(
                        TRequest request,
                        RequestHandlerDelegate next,
                        CancellationToken cancellationToken)
                    {
                        return next();
                    }
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.BehaviorContainer.LoggingBehavior<>");

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithRecordBehavior_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal sealed record LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().ContainSingle();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithInheritedBehaviorInterface_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal abstract class BaseBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }

            internal sealed class LoggingBehavior<TRequest>
                : BaseBehavior<TRequest>
                where TRequest : IRequest;
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ImplementationType.Should().Be(
            "global::Application.LoggingBehavior<>");

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithPartialBehavior_ReturnsSingleDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            internal sealed partial class LoggingBehavior<TRequest>
                where TRequest : IRequest
            {
            }

            internal sealed partial class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().ContainSingle();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithAdditionalGenericConstraint_ReturnsDescriptor()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Application;

            public interface ITransactionalRequest : IRequest;

            internal sealed class TransactionBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : ITransactionalRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.IsOpenGeneric.Should().BeTrue();
        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithAbstractBehavior_ReturnsNoResult()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            internal abstract class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public abstract Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken);
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithUnrelatedClass_ReturnsNoResult()
    {
        // Arrange
        const string source = """
            namespace Application;

            internal sealed class ProductService;
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithBehaviorInterface_ReturnsNoResult()
    {
        // Arrange
        const string source = """
            using Mediatron;

            internal interface ILoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest;
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }

    [Fact]
    public void Discover_WithStructBehavior_ReturnsNoResult()
    {
        // Arrange
        const string source = """
            using Mediatron;
            using System.Threading;
            using System.Threading.Tasks;

            public sealed record TestRequest : IRequest;

            internal readonly struct LoggingBehavior
                : IPipelineBehavior<TestRequest>
            {
                public Task Handle(
                    TestRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
            """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        _ = results.Should().BeEmpty();
    }


    [Fact]
    public void Discover_WithFileLocalBehavior_ReturnsMED011Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        file sealed class LoggingBehavior<TRequest>
            : IPipelineBehavior<TRequest>
            where TRequest : IRequest
        {
            public Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED011");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        _ = diagnostic.Location.IsInSource.Should().BeTrue();
    }

    [Theory]
    [InlineData("private")]
    [InlineData("protected")]
    public void Discover_WithInaccessibleNestedBehavior_ReturnsMED011Diagnostic(string accessibility)
    {
        // Arrange
        string source = $$"""
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal class BehaviorContainer
        {
            {{accessibility}} sealed class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED011");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithInaccessibleContainingType_ReturnsMED011Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal class OuterContainer
        {
            private class InnerContainer
            {
                public sealed class LoggingBehavior<TRequest>
                    : IPipelineBehavior<TRequest>
                    where TRequest : IRequest
                {
                    public Task Handle(
                        TRequest request,
                        RequestHandlerDelegate next,
                        CancellationToken cancellationToken)
                    {
                        return next();
                    }
                }
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED011");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithAdditionalGenericParameter_ReturnsMED012Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal sealed class LoggingBehavior<TRequest, TExtra>
            : IPipelineBehavior<TRequest>
            where TRequest : IRequest
        {
            public Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        _ = diagnostic.Location.IsInSource.Should().BeTrue();
    }

    [Fact]
    public void Discover_WithReversedGenericParameters_ReturnsMED012Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal sealed class LoggingBehavior<TResponse, TRequest>
            : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
        {
            public Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithPartiallyClosedGenericBehavior_ReturnsMED012Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal sealed class LoggingBehavior<TRequest>
            : IPipelineBehavior<TRequest, int>
            where TRequest : IRequest<int>
        {
            public Task<int> Handle(
                TRequest request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithConstructedGenericRequestArgument_ReturnsMED012Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        public sealed record TestRequest<T> : IRequest;

        internal sealed class LoggingBehavior<T>
            : IPipelineBehavior<TestRequest<T>>
        {
            public Task Handle(
                TestRequest<T> request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithGenericContainingType_ReturnsMED012Diagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        internal class BehaviorContainer<T>
        {
            internal sealed class LoggingBehavior<TRequest>
                : IPipelineBehavior<TRequest>
                where TRequest : IRequest
            {
                public Task Handle(
                    TRequest request,
                    RequestHandlerDelegate next,
                    CancellationToken cancellationToken)
                {
                    return next();
                }
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        _ = result.Behaviors.Should().BeEmpty();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Discover_WithValidAndInvalidInterfaces_ReturnsDescriptorAndDiagnostic()
    {
        // Arrange
        const string source = """
        using Mediatron;
        using System.Threading;
        using System.Threading.Tasks;

        public sealed record OtherRequest : IRequest<int>;

        internal sealed class LoggingBehavior<TRequest>
            : IPipelineBehavior<TRequest>,
              IPipelineBehavior<OtherRequest, int>
            where TRequest : IRequest
        {
            public Task Handle(
                TRequest request,
                RequestHandlerDelegate next,
                CancellationToken cancellationToken)
            {
                return next();
            }

            public Task<int> Handle(
                OtherRequest request,
                RequestHandlerDelegate<int> next,
                CancellationToken cancellationToken)
            {
                return next();
            }
        }
        """;

        // Act
        ImmutableArray<BehaviorDiscoveryResult> results = Discover(source);

        // Assert
        BehaviorDiscoveryResult result = results.Should().ContainSingle().Which;

        BehaviorDescriptor descriptor = result.Behaviors.Should().ContainSingle().Which;

        _ = descriptor.ServiceType.Should().Be("global::Mediatron.IPipelineBehavior<>");
        _ = descriptor.IsOpenGeneric.Should().BeTrue();

        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED012");
        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }








    private static ImmutableArray<BehaviorDiscoveryResult> Discover(string source)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        CSharpCompilation compilation =
            DiscoveryCompilationFactory.Create(source, "Behavior.cs");

        ImmutableArray<Diagnostic> compilationErrors = compilation
            .GetDiagnostics(cancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToImmutableArray();

        _ = compilationErrors.Should().BeEmpty();

        BehaviorDiscoveryTestGenerator generator = new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        _ = driver.RunGenerators(compilation, cancellationToken);

        return generator.Results;
    }

    private sealed class BehaviorDiscoveryTestGenerator : IIncrementalGenerator
    {
        public ImmutableArray<BehaviorDiscoveryResult> Results { get; private set; } = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<BehaviorDiscoveryResult> behaviors = context.SyntaxProvider
                .CreateSyntaxProvider(
                    static (node, _) => node is TypeDeclarationSyntax,
                    BehaviorDiscovery.Discover)
                .Where(static result => result != null)
                .Select(static (result, _) => result!);

            context.RegisterSourceOutput(
                behaviors.Collect(),
                (_, results) => Results = results);
        }
    }
}
