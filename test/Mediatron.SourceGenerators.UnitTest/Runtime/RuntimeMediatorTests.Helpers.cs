using System.Reflection;
using System.Runtime.Loader;

using Mediatron.SourceGenerators.UnitTest.Helpers;

namespace Mediatron.SourceGenerators.UnitTest.Runtime;

public sealed partial class RuntimeMediatorTests
{
    private static async Task Execute(string methodName, params object[] arguments)
    {
        AssemblyLoadContext context = new("RuntimeMediatorTest", isCollectible: true);

        try
        {
            Assembly assembly = GeneratedCompilationFactory.Load(context, AssemblyBytes.Value);

            MethodInfo method = assembly.GetType("Application.RuntimeProbe")!.GetMethod(methodName)!;

            Task task = (Task)method.Invoke(null, arguments)!;

            await task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        finally
        {
            context.Unload();
        }
    }

    private static async Task<T> Execute<T>(string methodName)
    {
        AssemblyLoadContext context = new("RuntimeMediatorTest", isCollectible: true);

        try
        {
            Assembly assembly = GeneratedCompilationFactory.Load(context, AssemblyBytes.Value);

            MethodInfo method = assembly.GetType("Application.RuntimeProbe")!.GetMethod(methodName)!;

            Task<T> task = (Task<T>)method.Invoke(null, null)!;

            return await task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        finally
        {
            context.Unload();
        }
    }
}
