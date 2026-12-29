namespace HeatKeeper.Server.Schedules;

public class ValidateSchedule(ICronExpressionValidator cronExpressionValidator) : IValidator<IScheduleCommand>
{
    public Task Validate(IScheduleCommand command)
    {
        if (!cronExpressionValidator.Validate(command.CronExpression))
        {
            command.SetProblemResult($"The cron expression {command.CronExpression} is not valid for schedule {command.Name}", StatusCodes.Status400BadRequest);
        }

        return Task.CompletedTask;
    }
}
