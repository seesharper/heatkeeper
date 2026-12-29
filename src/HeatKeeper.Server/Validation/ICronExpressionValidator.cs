using Janitor;

namespace HeatKeeper.Server.Validation;

public interface ICronExpressionValidator
{
    bool Validate(string cronExpression);
}

/// <summary>
/// Accepts exactly the cron expressions that Janitor's <see cref="CronSchedule"/> accepts:
/// five fields, six fields where the first field is seconds, and macros such as <c>@daily</c>.
/// </summary>
public class CronExpressionValidator : ICronExpressionValidator
{
    public bool Validate(string cronExpression)
    {
        try
        {
            _ = new CronSchedule(cronExpression);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            // Null, empty or whitespace.
            return false;
        }
    }
}
