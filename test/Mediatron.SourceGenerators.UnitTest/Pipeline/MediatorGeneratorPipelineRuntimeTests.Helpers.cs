using System.Reflection;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis.Emit;
using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineRuntimeTests
{
    private static Assembly Compile(string source)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        CSharpCompilation compilation = DiscoveryCompilationFactory
            .Create(source, "Application.cs")
            .WithAssemblyName($"PipelineTests_{Guid.NewGuid():N}");

        CSharpParseOptions parseOptions =
            (CSharpParseOptions)compilation.SyntaxTrees.First().Options;

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [new MediatorGenerator().AsSourceGenerator()],
            parseOptions: parseOptions);

        _ = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out Compilation generatedCompilation,
            out ImmutableArray<Diagnostic> generatorDiagnostics,
            cancellationToken);

        _ = generatorDiagnostics.Should().BeEmpty();

        using MemoryStream stream = new();

        EmitResult emitResult = generatedCompilation.Emit(
            stream,
            cancellationToken: cancellationToken);

        ImmutableArray<Diagnostic> errors = emitResult.Diagnostics
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToImmutableArray();

        _ = errors.Should().BeEmpty();
        _ = emitResult.Success.Should().BeTrue();

        return Assembly.Load(stream.ToArray());
    }

    private static ServiceProvider CreateServiceProvider(
        Assembly assembly,
        List<string> executionOrder)
    {
        IServiceCollection services = new ServiceCollection();

        _ = services.AddSingleton(executionOrder);

        Type extensionsType = assembly.GetType(
            "Mediatron.ServiceCollectionExtensions",
            throwOnError: true)!;

        MethodInfo registrationMethod = extensionsType.GetMethod(
            "AddMediatron",
            BindingFlags.Public | BindingFlags.Static)!;

        _ = registrationMethod.Invoke(null, [services]);

        return services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
    }

    private static object ResolveMediator(
        Assembly assembly,
        IServiceProvider serviceProvider)
    {
        Type mediatorType = assembly.GetType(
            "Mediatron.IMediator",
            throwOnError: true)!;

        return serviceProvider.GetRequiredService(mediatorType);
    }

    private static object CreateInstance(
        Assembly assembly,
        string typeName)
    {
        Type type = assembly.GetType(
            typeName,
            throwOnError: true)!;

        return Activator.CreateInstance(type)!;
    }

    private static Task SendAsync(
        object mediator,
        object request,
        CancellationToken cancellationToken)
    {
        return (Task)Invoke(
            mediator,
            "SendAsync",
            request,
            cancellationToken);
    }

    private static Task<TResponse> SendAsync<TResponse>(
        object mediator,
        object request,
        CancellationToken cancellationToken)
    {
        return (Task<TResponse>)Invoke(
            mediator,
            "SendAsync",
            request,
            cancellationToken);
    }

    private static Task PublishAsync(
        object mediator,
        object notification,
        CancellationToken cancellationToken)
    {
        return (Task)Invoke(
            mediator,
            "PublishAsync",
            notification,
            cancellationToken);
    }

    private static object Invoke(
        object mediator,
        string methodName,
        object message,
        CancellationToken cancellationToken)
    {
        MethodInfo method = mediator.GetType().GetMethod(
            methodName,
            [message.GetType(), typeof(CancellationToken)])!;

        return method.Invoke(
            mediator,
            [message, cancellationToken])!;
    }
}
