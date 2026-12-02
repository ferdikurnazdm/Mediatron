using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.Loader;

using FluentAssertions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.DependencyInjection;

namespace Mediatron.SourceGenerators.UnitTest.Helpers;

internal static class GeneratedCompilationFactory
{
    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.CSharp12);

    private static readonly ImmutableArray<MetadataReference> References = CreateReferences();

    public static CSharpCompilation Create(string source, string assemblyName = "GeneratedApplication")
    {
        return CSharpCompilation.Create(
            assemblyName,
            new[] { Parse(source) },
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }

    public static SyntaxTree Parse(string source)
    {
        return CSharpSyntaxTree.ParseText(source, ParseOptions, path: "Application.cs");
    }

    public static GeneratorDriver CreateDriver(bool trackSteps = false)
    {
        return CSharpGeneratorDriver.Create(
            new[] { new MediatorGenerator().AsSourceGenerator() },
            parseOptions: ParseOptions,
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackSteps));
    }

    public static GeneratorDriverRunResult Generate(string source)
    {
        GeneratorDriver driver = CreateDriver().RunGenerators(Create(source));

        return driver.GetRunResult();
    }

    public static Compilation GenerateCompilation(string source)
    {
        GeneratorDriver driver = CreateDriver();

        driver = driver.RunGeneratorsAndUpdateCompilation(
            Create(source), out Compilation output, out ImmutableArray<Diagnostic> diagnostics);

        AssertNoErrors(diagnostics);
        AssertNoErrors(output.GetDiagnostics());
        driver.GetRunResult().Results.Single().Exception.Should().BeNull();

        return output;
    }

    public static void AssertNoErrors(IEnumerable<Diagnostic> diagnostics)
    {
        string[] errors = diagnostics.Where(item => item.Severity == DiagnosticSeverity.Error)
            .Select(item => item.ToString()).ToArray();

        errors.Should().BeEmpty(string.Join(Environment.NewLine, errors));
    }

    public static string GetSource(GeneratorDriverRunResult result, string hintName)
    {
        return result.Results.Single().GeneratedSources.Single(item => item.HintName == hintName)
            .SourceText.ToString();
    }

    public static byte[] Emit(Compilation compilation)
    {
        using MemoryStream stream = new();

        Microsoft.CodeAnalysis.Emit.EmitResult result = compilation.Emit(stream);

        AssertNoErrors(result.Diagnostics);
        result.Success.Should().BeTrue();

        return stream.ToArray();
    }

    public static Assembly Load(AssemblyLoadContext context, byte[] bytes)
    {
        using MemoryStream stream = new(bytes);

        return context.LoadFromStream(stream);
    }

    private static ImmutableArray<MetadataReference> CreateReferences()
    {
        string trustedAssemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;

        return trustedAssemblies.Split(Path.PathSeparator)
            .Append(typeof(IRequest).Assembly.Location)
            .Append(typeof(IServiceCollection).Assembly.Location)
            .Append(typeof(ServiceCollection).Assembly.Location)
            .Append(typeof(ServiceProvider).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToImmutableArray();
    }
}
