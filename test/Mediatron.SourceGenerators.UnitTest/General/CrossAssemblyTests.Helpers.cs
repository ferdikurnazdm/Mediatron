using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis.Emit;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed partial class CrossAssemblyTests
{
    private static CSharpCompilation CreateConsumer(Compilation application)
    {
        MetadataReference reference = MetadataReference.CreateFromImage(
            GeneratedCompilationFactory.Emit(application));

        return GeneratedCompilationFactory.Create(
            ConsumerSource,
            "GeneratedConsumer")
            .AddReferences(reference);
    }

    private static CSharpCompilation CreateNotificationConsumerCompilation(
        string applicationSource,
        string consumerSource)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        Compilation application = GeneratedCompilationFactory.GenerateCompilation(
            applicationSource);

        using MemoryStream stream = new();

        EmitResult emitResult = application.Emit(
            stream,
            cancellationToken: cancellationToken);

        _ = emitResult.Success.Should().BeTrue(
            string.Join(
                Environment.NewLine,
                emitResult.Diagnostics.Select(diagnostic =>
                    diagnostic.ToString())));

        MetadataReference applicationReference = MetadataReference.CreateFromImage(
            stream.ToArray());

        IEnumerable<MetadataReference> references = application.References
            .Append(applicationReference);

        SyntaxTree syntaxTree = GeneratedCompilationFactory.Parse(consumerSource);

        return CSharpCompilation.Create(
            "NotificationConsumerAssembly",
            new[] { syntaxTree },
            references,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }
}
