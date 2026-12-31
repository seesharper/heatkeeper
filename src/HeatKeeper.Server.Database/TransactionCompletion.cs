using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HeatKeeper.Abstractions.Transactions;

/// <summary>
/// Defers work until the transaction that <see cref="TransactionalCommandHandler{TCommand}"/> has started in the
/// current scope has been committed.
/// </summary>
public interface ITransactionCompletion
{
    /// <summary>
    /// Executes <paramref name="action"/> when the outermost transaction in the current scope has been committed,
    /// or right away if no transaction is active. The action is discarded if the transaction is rolled back.
    /// </summary>
    /// <remarks>
    /// Use this for work that must not happen while the transaction holds the database's write lock, for instance
    /// work that waits for another connection to write to the database.
    /// </remarks>
    /// <param name="action">The action to execute.</param>
    /// <returns>A task that completes when the action has executed, or right away if the action has been deferred.</returns>
    Task ExecuteAfterCommit(Func<Task> action);
}

/// <summary>
/// Keeps track of the transactions started by <see cref="TransactionalCommandHandler{TCommand}"/> in a scope,
/// and of the actions to execute when the outermost one has been committed.
/// </summary>
/// <remarks>
/// Nested commands share the transaction of the outermost command, which is only committed if every command
/// in it has committed. The actions follow the same rule.
/// </remarks>
public sealed class TransactionCompletion : ITransactionCompletion
{
    private readonly List<Func<Task>> _actions = [];
    private int _depth;
    private bool _rollbackOnly;

    /// <inheritdoc />
    public Task ExecuteAfterCommit(Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (_depth == 0)
        {
            return action();
        }

        _actions.Add(action);
        return Task.CompletedTask;
    }

    internal void Enter() => _depth++;

    /// <summary>
    /// Ends a transaction and returns the actions to execute, which are only returned when the outermost
    /// transaction has ended and every transaction in it has been committed.
    /// </summary>
    internal IReadOnlyList<Func<Task>> Exit(bool committed)
    {
        _rollbackOnly |= !committed;
        _depth--;
        if (_depth > 0)
        {
            return [];
        }

        Func<Task>[] actions = _rollbackOnly ? [] : [.. _actions];
        _actions.Clear();
        _rollbackOnly = false;
        return actions;
    }
}
