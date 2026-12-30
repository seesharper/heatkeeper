using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using CQRS.Command.Abstractions;
using Microsoft.Extensions.Logging;

namespace HeatKeeper.Abstractions.Transactions;

public class TransactionalCommandHandler<TCommand>(IDbConnection dbConnection, ICommandHandler<TCommand> commandHandler, TransactionCompletion transactionCompletion, ILogger<TransactionalCommandHandler<TCommand>> logger) : ICommandHandler<TCommand>
{
    public async Task HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        logger.LogDebug("Starting transaction for {typeof(TCommand)}", typeof(TCommand));
        transactionCompletion.Enter();
        var committed = false;
        IReadOnlyList<Func<Task>> afterCommitActions;
        try
        {
            using (var transaction = dbConnection.BeginTransaction())
            {
                await commandHandler.HandleAsync(command, cancellationToken);
                transaction.Commit();
                committed = true;
                logger.LogDebug("Transaction committed for {typeof(TCommand)}", typeof(TCommand));
            }
        }
        finally
        {
            afterCommitActions = transactionCompletion.Exit(committed);
        }

        foreach (var action in afterCommitActions)
        {
            await action();
        }
    }
}
