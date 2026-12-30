using HeatKeeper.Server.Jobs;
using Janitor;

namespace HeatKeeper.Server.Notifications;

[RequireBackgroundRole]
public record AddNotificationToJanitorCommand(long NotificationId, NotificationType NotificationType, string CronExpression);

public class AddNotificationToJanitor(IJanitor janitor) : ICommandHandler<AddNotificationToJanitorCommand>
{
    private const string Prefix = "ScheduledNotification";

    public Task HandleAsync(AddNotificationToJanitorCommand command, CancellationToken cancellationToken = default)
    {
        janitor.Schedule(builder =>
        {
            builder
                .WithName($"{Prefix}_{command.NotificationId}")
                .WithCategory(JobCategories.Notifications)
                .WithCronSchedule(command.CronExpression)
                .WithScheduledTask(async (ICommandExecutor commandExecutor, CancellationToken ct) =>
                {
                    await commandExecutor.ExecuteAsync(new SendScheduledNotificationCommand(command.NotificationId, command.NotificationType), ct);
                });
        });

        return Task.CompletedTask;
    }
}


