using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Models;
using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Discovery;

public sealed partial class NotificationHandlerDiscoveryTests
{
    private static NotificationHandlerDescriptor DiscoverSingle(string source)
        => Discover(source).Single();

    private static ImmutableArray<NotificationHandlerDescriptor> Discover(string source)
    {
        NotificationHandlerDiscoveryTestGenerator generator = RunGenerator(source);

        return generator.Handlers.ToImmutableArray();
    }

    private static NotificationHandlerDiscoveryTestGenerator RunGenerator(string source)
    {
        CSharpCompilation compilation = DiscoveryCompilationFactory.Create(
            source,
            "NotificationHandler.cs");

        NotificationHandlerDiscoveryTestGenerator generator =
            new();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generator.AsSourceGenerator());

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        _ = result.Results.Should().ContainSingle();

        _ = result.Results[0].Exception.Should().BeNull();

        return generator;
    }

    private sealed class NotificationHandlerDiscoveryTestGenerator : IIncrementalGenerator
    {
        public List<NotificationHandlerDescriptor> Handlers { get; }
            = [];

        public List<NotificationDescriptor> Notifications { get; }
            = [];

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<ImmutableArray<NotificationHandlerDescriptor>> handlers =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationHandlerDiscovery.IsCandidate,
                    NotificationHandlerDiscovery.Discover);

            IncrementalValuesProvider<NotificationDescriptor?> notifications =
                context.SyntaxProvider.CreateSyntaxProvider(
                    NotificationDiscovery.IsCandidate,
                    NotificationDiscovery.Discover);

            context.RegisterSourceOutput(
                handlers,
                (_, descriptors)
                => Handlers.AddRange(descriptors));

            context.RegisterSourceOutput(
                notifications,
                (_, notification) =>
                {
                    if (notification is not null)
                    {
                        Notifications.Add(notification);
                    }
                });
        }
    }
}
