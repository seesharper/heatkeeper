namespace HeatKeeper.Server.Jobs;

/// <summary>
/// The categories used to group the tasks scheduled with Janitor.
/// </summary>
public static class JobCategories
{
    /// <summary>Activates the schedules of heating programs.</summary>
    public const string Schedules = "Schedules";

    /// <summary>Sends scheduled notifications.</summary>
    public const string Notifications = "Notifications";

    /// <summary>Publishes sunrise and sunset events, and reschedules them every day.</summary>
    public const string Lighting = "Lighting";

    /// <summary>Recurring maintenance jobs such as setting channel states and importing energy prices.</summary>
    public const string System = "System";

    /// <summary>Publishes smart meter readings.</summary>
    public const string SmartMeter = "SmartMeter";
}
