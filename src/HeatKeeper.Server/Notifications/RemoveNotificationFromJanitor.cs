using HeatKeeper.Abstractions.Transactions;
using HeatKeeper.Server.Jobs;
using Janitor;

namespace HeatKeeper.Server.Notifications;

[RequireAdminRole]
public record RemoveNotificationFromJanitorCommand(long NotificationId);

public class RemoveNotificationFromJanitor(IJanitor janitor, ITransactionCompletion transactionCompletion) : ICommandHandler<RemoveNotificationFromJanitorCommand>
{
    // Deleting a task waits for an execution in progress, and the execution may be waiting for the write lock
    // held by our transaction. So the task is deleted when the transaction has been committed.
    public Task HandleAsync(RemoveNotificationFromJanitorCommand command, CancellationToken cancellationToken = default)
        => transactionCompletion.ExecuteAfterCommit(() => janitor.DeleteIfExists($"ScheduledNotification_{command.NotificationId}"));
}
