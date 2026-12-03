using Mediatron.SourceGenerators.UnitTest.Helpers;
using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.General;

public sealed class MediatorGeneratorTests
{
    [Fact]
    public void Generate_WhenApplicationHasValidRequest_EmitsThreeSourceFiles()
    {
        // Arrange
        string expectedHintName = HintNameGenerator.CreateRequestHintName(
            "global::Application.ProductQuery");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(
            GeneratedTestSources.Application);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources
            .Select(source => source.HintName)
            .Should().BeEquivalentTo(new[]
            {
                "Mediator.g.cs",
                expectedHintName,
                "ServiceCollectionExtensions.g.cs"
            });
    }

    [Fact]
    public void Generate_WhenApplicationHasNoRequests_EmitsNoSourceFiles()
    {
        // Arrange
        const string source = "public sealed class Product { }";

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();

        _ = result.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenRequestHasNoHandler_ReportsMED007AtRequestIdentifier()
    {
        // Arrange
        const string source = "using Mediatron; public sealed record MissingCommand : IRequest;";

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED007");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        _ = source.Substring(
                diagnostic.Location.SourceSpan.Start,
                diagnostic.Location.SourceSpan.Length)
            .Should().Be("MissingCommand");

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenRequestHasMultipleHandlers_ReportsMED008AndOmitsInvalidRequest()
    {
        // Arrange
        string source = GeneratedTestSources.Application +
                        GeneratedTestSources.DuplicateHandler;

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED008");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        _ = diagnostic.GetMessage().Should().Contain("Application.ProductHandler");

        _ = diagnostic.GetMessage().Should().Contain("Application.DuplicateHandler");

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenOneRequestIsInvalid_StillEmitsValidRequest()
    {
        // Arrange
        string source = GeneratedTestSources.Application +
                        GeneratedTestSources.DuplicateHandler +
                        GeneratedTestSources.VoidRequest;

        string expectedHintName = HintNameGenerator.CreateRequestHintName(
            "global::Application.DeleteCommand");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().ContainSingle(item => item.Id == "MED008");

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
                "Mediator.g.cs",
                expectedHintName,
                "ServiceCollectionExtensions.g.cs"
            });

        _ = GeneratedCompilationFactory
            .GetSource(result, "ServiceCollectionExtensions.g.cs")
            .Should().NotContain("ProductHandler");
    }

    [Fact]
    public void Generate_WhenVoidAndResponseRequestsAreValid_ProducesCompilableSource()
    {
        // Arrange
        string source = GeneratedTestSources.Application +
                        GeneratedTestSources.VoidRequest;

        // Act
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(source);

        // Assert
        INamedTypeSymbol mediator = compilation.GetTypeByMetadataName(
            "Mediatron.IMediator")!;

        _ = mediator.GetMembers("SendAsync")
            .OfType<IMethodSymbol>()
            .Should().HaveCount(2);
    }

    [Fact]
    public void Generate_WhenNestedRequestHasNullableGenericResponse_ProducesCompilableSource()
    {
        // Arrange
        const string source = """
            using System.Collections.Generic;
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public static class GetProduct
            {
                public sealed record Query : IRequest<List<string?>>;

                internal sealed class Handler : IRequestHandler<Query, List<string?>>
                {
                    public Task<List<string?>> Handle(
                        Query request,
                        CancellationToken cancellationToken)
                    {
                        return Task.FromResult(new List<string?> { null });
                    }
                }
            }
            """;

        // Act
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(source);

        // Assert
        INamedTypeSymbol mediator = compilation.GetTypeByMetadataName(
            "Mediatron.IMediator")!;

        IMethodSymbol method = mediator.GetMembers("SendAsync")
            .OfType<IMethodSymbol>()
            .Single();

        INamedTypeSymbol task = (INamedTypeSymbol)method.ReturnType;

        INamedTypeSymbol list = (INamedTypeSymbol)task.TypeArguments[0];

        _ = list.TypeArguments[0].NullableAnnotation.Should()
            .Be(NullableAnnotation.Annotated);
    }

    [Fact]
    public void Generate_WhenRequestNamesMatchAcrossNamespaces_EmitsDistinctFiles()
    {
        // Arrange
        string secondSource = GeneratedTestSources.Application
            .Replace("namespace Application;", "namespace Other;");

        string source = GeneratedTestSources.Application
                .Replace("namespace Application;", "namespace Application {") +
            "\n}\n" +
            secondSource
[secondSource.IndexOf("namespace Other;", StringComparison.Ordinal)..]
                .Replace("namespace Other;", "namespace Other {") +
            "\n}";

        string firstHintName = HintNameGenerator.CreateRequestHintName(
            "global::Application.ProductQuery");

        string secondHintName = HintNameGenerator.CreateRequestHintName(
            "global::Other.ProductQuery");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        string[] hints = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .ToArray();

        _ = hints.Should().BeEquivalentTo(new[]
        {
            "Mediator.g.cs",
            firstHintName,
            secondHintName,
            "ServiceCollectionExtensions.g.cs"
        });

        _ = hints.Distinct(StringComparer.OrdinalIgnoreCase)
            .Should().HaveCount(4);
    }

    [Fact]
    public void Generate_WhenRequestNamesDifferOnlyByCase_EmitsDistinctFiles()
    {
        // Arrange
        const string source = """
            using System.Threading;
            using System.Threading.Tasks;
            using Mediatron;

            namespace Application;

            public sealed record Query : IRequest<int>;

            public sealed record query : IRequest<int>;

            internal sealed class FirstHandler : IRequestHandler<Query, int>
            {
                public Task<int> Handle(
                    Query request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(1);
                }
            }

            internal sealed class SecondHandler : IRequestHandler<query, int>
            {
                public Task<int> Handle(
                    query request,
                    CancellationToken cancellationToken)
                {
                    return Task.FromResult(2);
                }
            }
            """;

        string firstHintName = HintNameGenerator.CreateRequestHintName(
            "global::Application.Query");

        string secondHintName = HintNameGenerator.CreateRequestHintName(
            "global::Application.query");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        string[] hints = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .ToArray();

        _ = hints.Should().BeEquivalentTo(new[]
        {
            "Mediator.g.cs",
            firstHintName,
            secondHintName,
            "ServiceCollectionExtensions.g.cs"
        });

        _ = hints.Distinct(StringComparer.OrdinalIgnoreCase)
            .Should().HaveCount(4);
    }

    [Fact]
    public void Generate_WhenOnlyNotificationExists_EmitsThreeSourceFiles()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;
        """;

        string expectedHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductCreatedEvent");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
            "Mediator.g.cs",
            expectedHint,
            "ServiceCollectionExtensions.g.cs"
            });
    }

    [Fact]
    public void Generate_WhenNotificationHasNoHandlers_ProducesCompilableSource()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;
        """;

        // Act
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(source);

        // Assert
        INamedTypeSymbol mediator = compilation.GetTypeByMetadataName(
            "Mediatron.IMediator")!;

        _ = mediator.GetMembers("PublishAsync")
            .OfType<IMethodSymbol>()
            .Should().ContainSingle();

        _ = mediator.GetMembers("SendAsync").Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenNotificationHasMultipleHandlers_RegistersAllHandlers()
    {
        // Arrange
        const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;

        internal sealed class FirstHandler : INotificationHandler<ProductCreatedEvent>
        {
            public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }

        internal sealed class SecondHandler : INotificationHandler<ProductCreatedEvent>
        {
            public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        string registration = GeneratedCompilationFactory.GetSource(
            result,
            "ServiceCollectionExtensions.g.cs");

        _ = registration.Should().Contain(
            "global::Application.FirstHandler", Exactly.Once());

        _ = registration.Should().Contain(
            "global::Application.SecondHandler", Exactly.Once());

        _ = registration.Should().Contain(
            "INotificationHandler<", Exactly.Twice());
    }

    [Fact]
    public void Generate_WhenMultipleNotificationsExist_EmitsSourceForEachNotification()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;

        public sealed record ProductDeletedEvent : INotification;
        """;

        string firstHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductCreatedEvent");

        string secondHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductDeletedEvent");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
            "Mediator.g.cs",
            firstHint,
            secondHint,
            "ServiceCollectionExtensions.g.cs"
            });
    }

    [Fact]
    public void Generate_WhenNotificationIsInternal_ReportsMED009()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        internal sealed record ProductCreatedEvent : INotification;
        """;

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED009");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        _ = source.Substring(
                diagnostic.Location.SourceSpan.Start,
                diagnostic.Location.SourceSpan.Length)
            .Should().Be("ProductCreatedEvent");

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenNotificationIsGeneric_ReportsMED010()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent<T> : INotification;
        """;

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        Diagnostic diagnostic = result.Diagnostics.Should().ContainSingle().Which;

        _ = diagnostic.Id.Should().Be("MED010");

        _ = diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);

        _ = diagnostic.Location.IsInSource.Should().BeTrue();

        _ = source.Substring(
                diagnostic.Location.SourceSpan.Start,
                diagnostic.Location.SourceSpan.Length)
            .Should().Be("ProductCreatedEvent");

        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenValidAndInvalidNotificationsExist_EmitsOnlyValidNotification()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductCreatedEvent : INotification;

        internal sealed record ProductDeletedEvent : INotification;
        """;

        string expectedHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductCreatedEvent");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().ContainSingle(item => item.Id == "MED009");

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
            "Mediator.g.cs",
            expectedHint,
            "ServiceCollectionExtensions.g.cs"
            });
    }

    [Fact]
    public void Generate_WhenRequestAndNotificationExist_GeneratesBothMediatorMethods()
    {
        // Arrange
        string source = GeneratedTestSources.Application + """

        public sealed record ProductCreatedEvent : INotification;
        """;

        // Act
        Compilation compilation = GeneratedCompilationFactory.GenerateCompilation(source);

        // Assert
        INamedTypeSymbol mediator = compilation.GetTypeByMetadataName(
            "Mediatron.IMediator")!;

        _ = mediator.GetMembers("SendAsync")
            .OfType<IMethodSymbol>()
            .Should().ContainSingle();

        _ = mediator.GetMembers("PublishAsync")
            .OfType<IMethodSymbol>()
            .Should().ContainSingle();
    }

    [Fact]
    public void Generate_WhenRequestIsInvalid_StillGeneratesValidNotification()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record MissingCommand : IRequest;

        public sealed record ProductCreatedEvent : INotification;
        """;

        string notificationHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductCreatedEvent");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory.Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().ContainSingle(item
                => item.Id == "MED007");

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
            "Mediator.g.cs",
            notificationHint,
            "ServiceCollectionExtensions.g.cs"
            });
    }

    [Fact]
    public void Generate_WhenNotificationIsNested_ProducesCompilableSource()
    {
        // Arrange
        const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public static class ProductEvents
        {
            public sealed record Created : INotification;

            internal sealed class Handler : INotificationHandler<Created>
            {
                public Task Handle(Created notification, CancellationToken cancellationToken)
                {
                    return Task.CompletedTask;
                }
            }
        }
        """;

        // Act
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(source);

        // Assert
        INamedTypeSymbol mediator = compilation.GetTypeByMetadataName(
            "Mediatron.IMediator")!;

        IMethodSymbol method = mediator.GetMembers("PublishAsync")
            .OfType<IMethodSymbol>()
            .Single();

        _ = method.Parameters[0].Type.ToDisplayString()
            .Should().Be("Application.ProductEvents.Created");
    }

    [Fact]
    public void Generate_WhenNotificationNamesDifferOnlyByCase_EmitsDistinctFiles()
    {
        // Arrange
        const string source = """
        using Mediatron;

        namespace Application;

        public sealed record ProductEvent : INotification;

        public sealed record productEvent : INotification;
        """;

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();
        _ = result.Diagnostics.Should().BeEmpty();

        string[] hints = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .ToArray();

        _ = hints.Should().HaveCount(4);

        _ = hints.Distinct(StringComparer.OrdinalIgnoreCase)
            .Should().HaveCount(4);
    }

    [Fact]
    public void Generate_WhenSameTypeImplementsRequestAndNotification_EmitsDistinctFiles()
    {
        // Arrange
        const string source = """
        using System.Threading;
        using System.Threading.Tasks;
        using Mediatron;

        namespace Application;

        public sealed record ProductEvent : IRequest, INotification;

        internal sealed class ProductHandler :
            IRequestHandler<ProductEvent>,
            INotificationHandler<ProductEvent>
        {
            public Task Handle(ProductEvent message, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
        """;

        string requestHint = HintNameGenerator.CreateRequestHintName(
            "global::Application.ProductEvent");

        string notificationHint = HintNameGenerator.CreateNotificationHintName(
            "global::Application.ProductEvent");

        // Act
        GeneratorDriverRunResult result = GeneratedCompilationFactory
            .Generate(source);

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();

        _ = result.Diagnostics.Should().BeEmpty();

        _ = result.Results.Single().GeneratedSources
            .Select(item => item.HintName)
            .Should().BeEquivalentTo(new[]
            {
            "Mediator.g.cs",
            requestHint,
            notificationHint,
            "ServiceCollectionExtensions.g.cs"
            });

        _ = GeneratedCompilationFactory.GetSource(result, requestHint)
            .Should().Contain("SendAsync");

        _ = GeneratedCompilationFactory.GetSource(result, notificationHint)
            .Should().Contain("PublishAsync");
    }

}
