using System.Collections.Concurrent;

namespace HeatKeeper.Server.Events;

/// <summary>
/// A catalog for registering and retrieving action metadata, keyed by action ID.
/// </summary>
public sealed class ActionCatalog
{
    private readonly ConcurrentDictionary<int, ActionDetails> _actions = new();

    /// <summary>
    /// Registers an action in the catalog.
    /// </summary>
    /// <param name="action">The action metadata to register</param>
    /// <exception cref="InvalidOperationException">Thrown if an action with the same ID is already registered.</exception>
    public void Register(ActionDetails action)
    {
        if (!_actions.TryAdd(action.Id, action))
        {
            var existing = _actions[action.Id];
            throw new InvalidOperationException(
                $"Duplicate action ID {action.Id}: '{action.Name}' conflicts with already registered action '{existing.Name}'.");
        }
    }

    /// <summary>
    /// Attempts to retrieve action metadata by action ID.
    /// </summary>
    /// <param name="id">The action ID</param>
    /// <param name="action">The retrieved action metadata, if found</param>
    /// <returns>True if the action was found, false otherwise</returns>
    public bool TryGetActionDetails(int id, out ActionDetails action) => _actions.TryGetValue(id, out action!);

    /// <summary>
    /// Gets action details by action ID.
    /// </summary>
    /// <param name="id">The action ID</param>
    /// <returns>The action details</returns>
    /// <exception cref="KeyNotFoundException">Thrown if no action with the given ID is registered.</exception>
    public ActionDetails GetActionDetails(int id)
        => _actions.TryGetValue(id, out var action)
            ? action
            : throw new KeyNotFoundException($"No action with ID {id} is registered.");

    /// <summary>
    /// Lists all registered actions with their metadata.
    /// </summary>
    /// <returns>A list of action metadata ordered by display name</returns>
    public IReadOnlyList<ActionDetails> List()
        => _actions.Values
            .OrderBy(a => a.DisplayName)
            .ToList();
}
