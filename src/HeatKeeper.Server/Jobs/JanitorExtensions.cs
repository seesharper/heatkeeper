using Janitor;

namespace HeatKeeper.Server.Jobs;

public static class JanitorExtensions
{
    /// <summary>
    /// Deletes a task, unless it no longer exists. Janitor deletes a task by itself when its schedule has no more
    /// occurrences, so a task that was scheduled might be gone.
    /// </summary>
    public static async Task DeleteIfExists(this IJanitor janitor, string taskName)
    {
        try
        {
            await janitor.Delete(taskName);
        }
        catch (KeyNotFoundException)
        {
            // Already deleted.
        }
    }
}
