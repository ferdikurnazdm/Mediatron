namespace Mediatron.SourceGenerators.UnitTest.Pipeline;

public sealed partial class MediatorGeneratorPipelineIncrementalTests
{
    [Fact]
    public void Generate_WhenFirstBehaviorIsAdded_EnablesPipelineDispatch()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation();

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        compilation = compilation.AddSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeFalse();

        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(firstResult).Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Twice());

        _ = GetRequestSource(secondResult).Should().Contain(
            "return global::Mediatron.PipelineExecutor.ExecuteAsync(",
            Exactly.Twice());

        _ = GetDependencyInjectionSource(firstResult).Should().NotContain(
            "LoggingBehavior");

        _ = GetDependencyInjectionSource(secondResult).Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)");

        AssertHasBehaviorsModified(secondResult);
    }

    [Fact]
    public void Generate_WhenSecondBehaviorIsAdded_PreservesRequestSource()
    {
        // Arrange
        SyntaxTree firstBehaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(firstBehaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree secondBehaviorTree = Parse(
            SecondBehaviorSource,
            "ValidationBehavior.cs");

        compilation = compilation.AddSyntaxTrees(secondBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeTrue();

        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        _ = GetDependencyInjectionSource(secondResult).Should().NotBe(
            GetDependencyInjectionSource(firstResult));

        _ = GetDependencyInjectionSource(secondResult).Should().Contain(
            "typeof(global::Application.ValidationBehavior<,>)");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenBehaviorBodyChanges_PreservesGeneratedSources()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        string updatedSource = FirstBehaviorSource.Replace(
            "return next();",
            "cancellationToken.ThrowIfCancellationRequested(); return next();");

        SyntaxTree updatedBehaviorTree = Parse(
            updatedSource,
            "LoggingBehavior.cs");

        compilation = compilation.ReplaceSyntaxTree(
            behaviorTree,
            updatedBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertHasBehaviorsUnchanged(secondResult);

        AssertStepUnchanged(
            secondResult,
            "ValidatedBehaviors");
    }

    [Fact]
    public void Generate_WhenBehaviorIsRenamed_UpdatesOnlyDependencyInjectionSource()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        string updatedSource = FirstBehaviorSource.Replace(
            "LoggingBehavior",
            "PerformanceBehavior");

        SyntaxTree updatedBehaviorTree = Parse(
            updatedSource,
            "LoggingBehavior.cs");

        compilation = compilation.ReplaceSyntaxTree(
            behaviorTree,
            updatedBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        _ = GetNotificationSource(secondResult).Should().Be(
            GetNotificationSource(firstResult));

        _ = GetMediatorSource(secondResult).Should().Be(
            GetMediatorSource(firstResult));

        string dependencyInjectionSource = GetDependencyInjectionSource(secondResult);

        _ = dependencyInjectionSource.Should().Contain(
            "typeof(global::Application.PerformanceBehavior<,>)");

        _ = dependencyInjectionSource.Should().NotContain(
            "LoggingBehavior");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenOneOfMultipleBehaviorsIsRemoved_PreservesPipelineDispatch()
    {
        // Arrange
        SyntaxTree firstBehaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        SyntaxTree secondBehaviorTree = Parse(
            SecondBehaviorSource,
            "ValidationBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(firstBehaviorTree, secondBehaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        compilation = compilation.RemoveSyntaxTrees(secondBehaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(secondResult).Should().BeTrue();

        _ = GetRequestSource(secondResult).Should().Be(
            GetRequestSource(firstResult));

        string dependencyInjectionSource = GetDependencyInjectionSource(secondResult);

        _ = dependencyInjectionSource.Should().Contain(
            "typeof(global::Application.LoggingBehavior<,>)");

        _ = dependencyInjectionSource.Should().NotContain(
            "ValidationBehavior");

        AssertHasBehaviorsUnchanged(secondResult);
    }

    [Fact]
    public void Generate_WhenLastBehaviorIsRemoved_RestoresDirectDispatch()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        compilation = compilation.RemoveSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetHasBehaviors(firstResult).Should().BeTrue();

        _ = GetHasBehaviors(secondResult).Should().BeFalse();

        _ = GetRequestSource(secondResult).Should().Contain(
            "return handler.Handle(request, cancellationToken);",
            Exactly.Twice());

        _ = GetRequestSource(secondResult).Should().NotContain(
            "PipelineExecutor");

        _ = GetDependencyInjectionSource(secondResult).Should().NotContain(
            "IPipelineBehavior");

        AssertHasBehaviorsModified(secondResult);
    }

    [Fact]
    public void Generate_WhenUnrelatedClassIsAdded_PreservesGeneratedSources()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        const string unrelatedSource = """
            namespace Application;

            internal sealed class ProductService;
            """;

        SyntaxTree unrelatedTree = Parse(
            unrelatedSource,
            "ProductService.cs");

        compilation = compilation.AddSyntaxTrees(unrelatedTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertHasBehaviorsUnchanged(secondResult);

        AssertStepUnchanged(secondResult, "ValidatedBehaviors");
    }

    [Fact]
    public void Generate_WhenFirstBehaviorIsAdded_PreservesNotificationSource()
    {
        // Arrange
        CSharpCompilation compilation = CreateCompilation();

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        compilation = compilation.AddSyntaxTrees(behaviorTree);

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetNotificationSource(secondResult).Should().Be(
            GetNotificationSource(firstResult));

        _ = GetMediatorSource(secondResult).Should().Be(
            GetMediatorSource(firstResult));

        AssertStepUnchanged(secondResult, "ValidatedNotifications");

        AssertStepUnchanged(secondResult, "HasMessages");
    }

    [Fact]
    public void Generate_WithUnchangedCompilation_CachesBehaviorSteps()
    {
        // Arrange
        SyntaxTree behaviorTree = Parse(
            FirstBehaviorSource,
            "LoggingBehavior.cs");

        CSharpCompilation compilation = CreateCompilation()
            .AddSyntaxTrees(behaviorTree);

        GeneratorDriver driver = CreateDriver();

        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult firstResult = driver.GetRunResult();

        // Act
        driver = RunGenerator(driver, compilation);

        GeneratorDriverRunResult secondResult = driver.GetRunResult();

        // Assert
        _ = GetCombinedSource(secondResult).Should().Be(
            GetCombinedSource(firstResult));

        AssertStepCached(secondResult, "BehaviorDiscovery");

        AssertStepCached(secondResult, "ValidatedBehaviors");

        AssertStepCached(secondResult, "HasBehaviors");
    }
}
