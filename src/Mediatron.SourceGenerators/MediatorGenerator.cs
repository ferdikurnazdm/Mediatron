using System.Collections.Immutable;
using System.Text;

using Mediatron.SourceGenerators.Discovery;
using Mediatron.SourceGenerators.Emitters;
using Mediatron.SourceGenerators.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Mediatron.SourceGenerators;

/// <summary>
/// Generates strongly typed mediator extension methods
/// for requests returning a response.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class MediatorGenerator : IIncrementalGenerator
{
    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValueProvider<ImmutableArray<RequestModel>> requests = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: RequestDiscovery.IsCandidate,
                transform: RequestDiscovery.Discover)
            .Where(static request => request is not null)
            .Select(static (request, _) => request!)
            .Collect();

        IncrementalValueProvider<string> assemblyName = context.CompilationProvider
            .Select(static (compilation, _) =>
                compilation.AssemblyName ?? "UnknownAssembly");

        IncrementalValueProvider<(ImmutableArray<RequestModel> Left, string Right)> sourceInput = requests.Combine(assemblyName);

        context.RegisterSourceOutput(
            sourceInput,
            static (context, input) =>
            {
                (ImmutableArray<RequestModel> requests, string? assemblyName) = input;

                if (requests.IsDefaultOrEmpty)
                {
                    return;
                }

                string source = MediatorEmitter.Emit(
                    requests,
                    assemblyName);

                context.AddSource(
                    "MediatorExtensions.g.cs",
                    SourceText.From(source, Encoding.UTF8));
            });
    }
}