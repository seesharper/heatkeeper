using HeatKeeper.Server.Events;
using HeatKeeper.Server.Jobs;
using HeatKeeper.Server.Locations.Api;
using HeatKeeper.Server.Yr;
using Janitor;
using Microsoft.Extensions.Logging;

namespace HeatKeeper.Server.Lighting;

[RequireBackgroundRole]
public record ScheduleSunriseAndSunsetEventsCommand(DateOnly Date);

public class ScheduleSunriseAndSunsetEvents(IQueryExecutor queryExecutor, TimeProvider timeProvider, IJanitor janitor, ILogger<ScheduleSunriseAndSunsetEvents> logger) : ICommandHandler<ScheduleSunriseAndSunsetEventsCommand>
{
    public async Task HandleAsync(ScheduleSunriseAndSunsetEventsCommand command, CancellationToken cancellationToken = default)
    {
        var locationCoordinates = await queryExecutor.ExecuteAsync(new GetLocationCoordinatesQuery(), cancellationToken);
        foreach (var location in locationCoordinates)
        {
            var sunEvents = await queryExecutor.ExecuteAsync(new GetSunEventsQuery(location.Id, command.Date), cancellationToken);
            if (sunEvents.SunriseUtc > timeProvider.GetUtcNow())
            {
                logger.LogInformation("Scheduling sunrise event for location {LocationId} at {SunriseTime}", location.Id, sunEvents.SunriseUtc);
                janitor.Schedule(builder =>
                {
                    logger.LogInformation("Scheduling sunrise event for location {LocationId} at {SunriseTime}", location.Id, sunEvents.SunriseUtc);
                    builder
                        .WithName($"Sunrise_Location_{location.Id}_{command.Date:yyyyMMdd}")
                        .WithCategory(JobCategories.Lighting)
                        .WithRunOnceSchedule(sunEvents.SunriseUtc)
                        .WithScheduledTask((IEventBus eventBus) => eventBus.PublishAsync(new SunriseEvent(location.Id)));
                });
                janitor.Schedule(builder =>
                {
                    logger.LogInformation("Scheduling sunrise event (second try) for location {LocationId} at {SunriseTime}", location.Id, sunEvents.SunriseUtc.AddMinutes(10));
                    builder
                    .WithName($"Sunrise_Location_{location.Id}_second_try_{command.Date:yyyyMMdd}")
                    .WithCategory(JobCategories.Lighting)
                    .WithRunOnceSchedule(sunEvents.SunriseUtc.AddMinutes(10))
                    .WithScheduledTask((IEventBus eventBus) => eventBus.PublishAsync(new SunriseEvent(location.Id)));
                });
            }

            if (sunEvents.SunsetUtc > timeProvider.GetUtcNow())
            {
                logger.LogInformation("Scheduling sunset event for location {LocationId} at {SunsetTime}", location.Id, sunEvents.SunsetUtc);
                janitor.Schedule(builder =>
                {
                    logger.LogInformation("Scheduling sunset event for location {LocationId} at {SunsetTime}", location.Id, sunEvents.SunsetUtc);
                    builder
                        .WithName($"Sunset_Location_{location.Id}_{command.Date:yyyyMMdd}")
                        .WithCategory(JobCategories.Lighting)
                        .WithRunOnceSchedule(sunEvents.SunsetUtc)
                        .WithScheduledTask((IEventBus eventBus) => eventBus.PublishAsync(new SunsetEvent(location.Id)));
                });
                janitor.Schedule(builder =>
                {
                    logger.LogInformation("Scheduling sunset event (second try) for location {LocationId} at {SunsetTime}", location.Id, sunEvents.SunsetUtc.AddMinutes(10));
                    builder
                    .WithName($"Sunset_Location_{location.Id}_second_try_{command.Date:yyyyMMdd}")
                    .WithCategory(JobCategories.Lighting)
                    .WithRunOnceSchedule(sunEvents.SunsetUtc.AddMinutes(10))
                    .WithScheduledTask((IEventBus eventBus) => eventBus.PublishAsync(new SunsetEvent(location.Id)));
                });
            }
        }
    }
}