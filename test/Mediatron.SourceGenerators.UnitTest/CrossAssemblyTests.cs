using System.Reflection;
using System.Runtime.Loader;

using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class CrossAssemblyTests
{
    private const string ConsumerSource = """
        using System.Threading.Tasks;
        using Application;
        using Mediatron;
        using Microsoft.Extensions.DependencyInjection;

        public static class Consumer
        {
            public static async Task<int> Execute()
            {
                ServiceCollection services = new();
                services.AddMediatron();
                using ServiceProvider provider = services.BuildServiceProvider();
                using IServiceScope scope = provider.CreateScope();
                IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                return await mediator.SendAsync(new ProductQuery(42));
            }
        }
        """;

    [Fact]
    public void Generate_WhenConsumerReferencesGeneratedApplication_DoesNotGenerateAnotherMediator()
    {
        // Arrange
        Compilation application = GeneratedCompilationFactory.GenerateCompilation(GeneratedTestSources.Application);
        CSharpCompilation consumer = CreateConsumer(application);

        // Act
        GeneratorDriver driver = GeneratedCompilationFactory.CreateDriver().RunGenerators(consumer, TestContext.Current.CancellationToken);
        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        _ = result.Results.Single().Exception.Should().BeNull();
        _ = result.Diagnostics.Should().BeEmpty();
        _ = result.Results.Single().GeneratedSources.Should().BeEmpty();
        GeneratedCompilationFactory.AssertNoErrors(consumer.GetDiagnostics(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SendAsync_WhenCalledFromConsumerAssembly_ReturnsHandlerResponse()
    {
        // Arrange
        Compilation application = GeneratedCompilationFactory.GenerateCompilation(GeneratedTestSources.Application);
        CSharpCompilation consumer = CreateConsumer(application);
        AssemblyLoadContext context = new("CrossAssemblyTest", isCollectible: true);

        try
        {
            _ = GeneratedCompilationFactory.Load(context, GeneratedCompilationFactory.Emit(application));
            Assembly assembly = GeneratedCompilationFactory.Load(context, GeneratedCompilationFactory.Emit(consumer));
            MethodInfo method = assembly.GetType("Consumer")!.GetMethod("Execute")!;

            // Act
            Task<int> task = (Task<int>)method.Invoke(null, null)!;
            int result = await task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

            // Assert
            _ = result.Should().Be(42);
        }
        finally
        {
            context.Unload();
        }
    }

    private static CSharpCompilation CreateConsumer(Compilation application)
    {
        MetadataReference reference = MetadataReference.CreateFromImage(GeneratedCompilationFactory.Emit(application));

        return GeneratedCompilationFactory.Create(ConsumerSource, "GeneratedConsumer").AddReferences(reference);
    }
}
