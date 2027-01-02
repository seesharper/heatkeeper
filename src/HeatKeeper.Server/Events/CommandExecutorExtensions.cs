using System.Reflection;
using CQRS.Command.Abstractions;
using CQRS.Execution;

namespace HeatKeeper.Server.Events;

internal static class CommandExecutorExtensions
{
    private static readonly MethodInfo _executeScopedMethod =
        typeof(ScopedCommandExecutorExtensions)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(m => m.Name == nameof(ScopedCommandExecutorExtensions.ExecuteScopedAsync)
                && m.GetParameters() is { Length: 3 } p
                && p[0].ParameterType == typeof(ICommandExecutor));

    /// <summary>
    /// Executes a command whose type is only known at runtime in its own scope.
    /// Exceptions propagate to the caller, which is responsible for logging them.
    /// </summary>
    internal static async Task ExecuteDynamicScopedAsync(this ICommandExecutor executor, object command, CancellationToken ct)
        => await (Task)_executeScopedMethod.MakeGenericMethod(command.GetType()).Invoke(null, [executor, command, ct]);
}
