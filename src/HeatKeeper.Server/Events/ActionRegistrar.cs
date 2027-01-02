using System.Reflection;
using LightInject;

namespace HeatKeeper.Server.Events;

/// <summary>
/// Registers the <see cref="ActionCatalog"/> in the DI container.
/// </summary>
public static class ActionRegistrar
{
    /// <summary>
    /// Discovers all command types with the [Action] attribute, builds <see cref="ActionDetails"/> for each using reflection,
    /// and registers the resulting <see cref="ActionCatalog"/> as a singleton instance in the DI container.
    /// The action command handlers themselves are registered like any other command handler.
    /// </summary>
    /// <param name="serviceRegistry">The LightInject service registry</param>
    /// <param name="assemblies">Assemblies to search for action command types</param>
    public static IServiceRegistry RegisterActions(
        this IServiceRegistry serviceRegistry,
        params Assembly[] assemblies)
    {
        var catalog = new ActionCatalog();

        var commandTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t.GetCustomAttribute<ActionAttribute>() != null);

        foreach (var commandType in commandTypes)
        {
            // Throws on duplicate action IDs so that misconfiguration fails at startup
            // rather than triggers silently executing the wrong action.
            var actionDetails = ActionDetailsBuilder.BuildFrom(commandType);
            catalog.Register(actionDetails);

            Console.WriteLine($"[SETUP] Registered action '{actionDetails.Name}' (ID: {actionDetails.Id}) -> {commandType.Name}");
        }

        return serviceRegistry.RegisterInstance(catalog);
    }
}