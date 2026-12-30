using HeatKeeper.Abstractions.Transactions;
using HeatKeeper.Server.Jobs;
using Janitor;

namespace HeatKeeper.Server.Schedules;

[RequireAdminRole]
public record RemoveScheduleFromJanitorCommand(long ScheduleId);

public class RemoveScheduleFromJanitor(IJanitor janitor, ITransactionCompletion transactionCompletion) : ICommandHandler<RemoveScheduleFromJanitorCommand>
{
    // Deleting a task waits for an execution in progress, and the execution may be waiting for the write lock
    // held by our transaction. So the task is deleted when the transaction has been committed.
    public Task HandleAsync(RemoveScheduleFromJanitorCommand command, CancellationToken cancellationToken = default)
        => transactionCompletion.ExecuteAfterCommit(() => janitor.DeleteIfExists($"Schedule_{command.ScheduleId}"));
}
