using System.Reflection;

using Mediatron.SourceGenerators.UnitTest.Helpers;

using Microsoft.CodeAnalysis.Emit;

namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed partial class NotificationRuntimeTests
{
    private static async Task<TResult> ExecuteAsync<TResult>(string methodName)
    {
        Assembly assembly = CreateRuntimeAssembly();

        Type scenarioType = assembly.GetType("Application.NotificationScenarios")!;

        MethodInfo method = scenarioType.GetMethod(
            methodName,
            BindingFlags.Public | BindingFlags.Static)!;

        object? invocation = method.Invoke(null, null);

        _ = invocation.Should().NotBeNull();

        Task<TResult> task = (Task<TResult>)invocation!;

        return await task.WaitAsync(
            TimeSpan.FromSeconds(10),
            TestContext.Current.CancellationToken);
    }

    private static Assembly CreateRuntimeAssembly()
    {
        Compilation compilation = GeneratedCompilationFactory
            .GenerateCompilation(RuntimeSource)
            .WithAssemblyName($"NotificationRuntimeTests_{Guid.NewGuid():N}");

        using MemoryStream stream = new();

        EmitResult result = compilation.Emit(
            stream,
            cancellationToken: TestContext.Current.CancellationToken);

        _ = result.Success.Should().BeTrue(
            string.Join(
                Environment.NewLine,
                result.Diagnostics.Select(diagnostic => diagnostic.ToString())));

        return Assembly.Load(stream.ToArray());
    }
}
