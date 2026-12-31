using HeatKeeper.Server.Notifications.Api;

namespace HeatKeeper.Server.Notifications;

public class WhenNotificationIsPatched(ICommandExecutor commandExecutor, ICommandHandler<PatchNotificationCommand> handler) : ICommandHandler<PatchNotificationCommand>
{
    public async Task HandleAsync(PatchNotificationCommand command, CancellationToken cancellationToken = default)
    {
        await handler.HandleAsync(command, cancellationToken);
        // Replaces the existing task without waiting for it, so we don't wait while our transaction holds the write lock.
        await commandExecutor.ExecuteAsync(new AddNotificationToJanitorCommand(command.Id, command.NotificationType, command.CronExpression), cancellationToken);
    }
}
