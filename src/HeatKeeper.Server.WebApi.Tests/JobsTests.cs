using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using HeatKeeper.Server.Jobs;
using Janitor;
using Xunit;

namespace HeatKeeper.Server.WebApi.Tests;

public class JobsTests : TestBase
{
    [Fact]
    public async Task ShouldGetScheduledJobs()
    {
        var client = Factory.CreateClient();
        var token = await client.AuthenticateAsAdminUser();

        var jobs = await client.Get(new GetScheduledJobsQuery(), token);

        jobs.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ShouldGroupScheduledJobsInCategories()
    {
        var testLocation = await Factory.CreateTestLocation();
        var client = testLocation.HttpClient;
        var notificationId = await client.Post(TestData.Notifications.DeadSensorNotification);

        var jobs = await client.Get(new GetScheduledJobsQuery(), testLocation.Token);

        jobs.Should().Contain(j => j.Name == "SetChannelStates" && j.Category == JobCategories.System);
        jobs.Should().Contain(j => j.Name == $"Schedule_{testLocation.ScheduleId}" && j.Category == JobCategories.Schedules);
        jobs.Should().Contain(j => j.Name == $"ScheduledNotification_{notificationId}" && j.Category == JobCategories.Notifications);
        jobs.Should().Contain(j => j.Name == "Reschedule_Sunrise_Sunset_Events" && j.Category == JobCategories.Lighting);
        jobs.Should().Contain(j => j.Name == "SmartMeterReadingsPublisher" && j.Category == JobCategories.SmartMeter);
        jobs.Should().NotContain(j => j.Category == ScheduledTask.DefaultCategory);
    }
}
