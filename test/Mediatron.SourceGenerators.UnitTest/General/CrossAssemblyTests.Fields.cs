namespace Mediatron.SourceGenerators.UnitTest;

public sealed partial class CrossAssemblyTests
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
}
