
using FluentAssertions;

using Mediatron.SourceGenerators.UnitTest.Helpers;
using Mediatron.SourceGenerators.Utilities;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Mediatron.SourceGenerators.UnitTest;

public sealed class IncrementalGeneratorTests
{
    private const string RegistrationHint = "ServiceCollectionExtensions.g.cs";

    private static readonly string RequestHint =
        HintNameGenerator.CreateRequestHintName("global::Application.ProductQuery");

    private static readonly string DeleteCommandHint =
        HintNameGenerator.CreateRequestHintName("global::Application.DeleteCommand");

    [Fact]
    public void Generate_WhenCompilationIsUnchanged_ReusesValidatedRequests()
    {
        // Arrange
        CSharpCompilation compilation = GeneratedCompilationFactory.Create(
            GeneratedTestSources.Application);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        // Act
        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult result = driver.GetRunResult();

        // Assert
        AssertStepReused(result, "ValidatedRequests");
        AssertStepReused(result, "HandlerLookup");
    }

    [Fact]
    public void Generate_WhenHandlerBodyChanges_ReusesRequestAndLookup()
    {
        // Arrange
        string changed = GeneratedTestSources.Application.Replace(
            "Task.FromResult(request.Id)",
            "Task.FromResult(request.Id + 1)");

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");
        AssertStepReused(second, "HandlerLookup");

        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenHandlerNameChanges_ReusesRequestAndUpdatesRegistration()
    {
        // Arrange
        string changed = GeneratedTestSources.Application.Replace(
            "ProductHandler",
            "RenamedHandler");

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");

        AssertSourceUnchanged(first, second, RequestHint);

        string firstRegistration = GeneratedCompilationFactory.GetSource(
            first,
            RegistrationHint);

        string secondRegistration = GeneratedCompilationFactory.GetSource(
            second,
            RegistrationHint);

        _ = secondRegistration.Should().Contain("RenamedHandler");
        _ = secondRegistration.Should().NotContain("ProductHandler");
        _ = secondRegistration.Should().NotBe(firstRegistration);
    }

    [Fact]
    public void Generate_WhenOnlyRequestLocationChanges_ReusesValidatedRequest()
    {
        // Arrange
        string changed = "// Leading comment\n\n" + GeneratedTestSources.Application;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertStepReused(second, "ValidatedRequests");

        AssertSourceUnchanged(first, second, RequestHint);
        AssertSourceUnchanged(first, second, RegistrationHint);
    }

    [Fact]
    public void Generate_WhenNewRequestIsAdded_PreservesExistingRequestSource()
    {
        // Arrange
        string changed = GeneratedTestSources.Application +
                        GeneratedTestSources.VoidRequest;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        AssertSourceUnchanged(first, second, RequestHint);

        _ = second.Results.Single().GeneratedSources
            .Select(source => source.HintName)
            .Should().Contain(DeleteCommandHint);
    }

    [Fact]
    public void Generate_WhenDuplicateHandlerIsAdded_RemovesPreviouslyGeneratedRequest()
    {
        // Arrange
        string changed = GeneratedTestSources.Application +
                        GeneratedTestSources.DuplicateHandler;

        // Act
        (GeneratorDriverRunResult first, GeneratorDriverRunResult second) = RunEdit(changed);

        // Assert
        _ = first.Results.Single().GeneratedSources.Should().NotBeEmpty();

        _ = second.Diagnostics.Should().ContainSingle(item => item.Id == "MED008");

        _ = second.Results.Single().GeneratedSources.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenMissingHandlerMoves_UpdatesDiagnosticLocation()
    {
        // Arrange
        const string original = "using Mediatron; public sealed record MissingCommand : IRequest;";

        string changed = "// Leading comment\n" + original;

        CSharpCompilation compilation = GeneratedCompilationFactory.Create(original);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        Diagnostic first = driver.GetRunResult().Diagnostics.Single();

        // Act
        compilation = compilation.ReplaceSyntaxTree(
            compilation.SyntaxTrees.Single(),
            GeneratedCompilationFactory.Parse(changed));

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        Diagnostic second = driver.GetRunResult().Diagnostics.Single();

        // Assert
        _ = first.Id.Should().Be("MED007");
        _ = second.Id.Should().Be("MED007");

        _ = second.Location.SourceSpan.Start.Should()
            .BeGreaterThan(first.Location.SourceSpan.Start);

        _ = changed.Substring(
                second.Location.SourceSpan.Start,
                second.Location.SourceSpan.Length)
            .Should().Be("MissingCommand");
    }

    private static (GeneratorDriverRunResult First, GeneratorDriverRunResult Second) RunEdit(
        string changed)
    {
        CSharpCompilation compilation = GeneratedCompilationFactory.Create(
            GeneratedTestSources.Application);

        GeneratorDriver driver = GeneratedCompilationFactory
            .CreateDriver(trackSteps: true)
            .RunGenerators(compilation, TestContext.Current.CancellationToken);

        GeneratorDriverRunResult first = driver.GetRunResult();

        compilation = compilation.ReplaceSyntaxTree(
            compilation.SyntaxTrees.Single(),
            GeneratedCompilationFactory.Parse(changed));

        driver = driver.RunGenerators(
            compilation,
            TestContext.Current.CancellationToken);

        GeneratorDriverRunResult second = driver.GetRunResult();

        _ = first.Results.Single().Exception.Should().BeNull();
        _ = second.Results.Single().Exception.Should().BeNull();

        return (first, second);
    }

    private static void AssertStepReused(
        GeneratorDriverRunResult result,
        string name)
    {
        IncrementalStepRunReason[] reasons = result.Results.Single()
            .TrackedSteps[name]
            .SelectMany(step => step.Outputs)
            .Select(output => output.Reason)
            .ToArray();

        _ = reasons.Should().NotBeEmpty();

        _ = reasons.Should().OnlyContain(
            reason => reason == IncrementalStepRunReason.Cached ||
                      reason == IncrementalStepRunReason.Unchanged);
    }

    private static void AssertSourceUnchanged(
        GeneratorDriverRunResult first,
        GeneratorDriverRunResult second,
        string hint)
    {
        string firstSource = GeneratedCompilationFactory.GetSource(first, hint);
        string secondSource = GeneratedCompilationFactory.GetSource(second, hint);

        _ = secondSource.Should().Be(firstSource);
    }
}
