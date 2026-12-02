//using Microsoft.CodeAnalysis;
//using Microsoft.CodeAnalysis.CSharp;

//namespace Mediatron.SourceGenerators.UnitTest.Helpers;

///// <summary>
///// Provides compilation utilities for source generator tests.
///// </summary>
//internal static class CompilationHelper
//{
//    private static readonly MetadataReference[] References =
//        CreateMetadataReferences();

//    public static CSharpCompilation CreateCompilation(
//        string source,
//        string assemblyName = "Mediatron.TestAssembly")
//    {
//        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
//            source,
//            new CSharpParseOptions(LanguageVersion.CSharp12));

//        return CSharpCompilation.Create(
//            assemblyName,
//            new[] { syntaxTree },
//            References,
//            new CSharpCompilationOptions(
//                OutputKind.DynamicallyLinkedLibrary,
//                nullableContextOptions: NullableContextOptions.Enable));
//    }

//    private static MetadataReference[] CreateMetadataReferences()
//    {
//        string trustedPlatformAssemblies =
//            AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string
//            ?? throw new InvalidOperationException(
//                "Trusted platform assemblies could not be resolved.");

//        return trustedPlatformAssemblies
//            .Split(Path.PathSeparator)
//            .Append(typeof(IRequest<>).Assembly.Location)
//            .Distinct(StringComparer.OrdinalIgnoreCase)
//            .Select(path =>
//                MetadataReference.CreateFromFile(path))
//            .ToArray();
//    }
//}
