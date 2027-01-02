using System;
using System.Collections.Generic;
using HeatKeeper.Server.Events;
using Xunit;

namespace HeatKeeper.Server.WebApi.Tests;

public class ActionCatalogTests
{
    [Fact]
    public void Register_WithDuplicateActionId_Throws()
    {
        var catalog = new ActionCatalog();
        catalog.Register(ActionDetailsBuilder.BuildFrom(typeof(TestSendNotificationCommand)));

        var exception = Assert.Throws<InvalidOperationException>(
            () => catalog.Register(ActionDetailsBuilder.BuildFrom(typeof(TestSendNotificationCommand))));

        Assert.Contains("Duplicate action ID -1", exception.Message);
    }

    [Fact]
    public void TryGetActionDetails_WithRegisteredId_ReturnsAction()
    {
        var catalog = new ActionCatalog();
        catalog.Register(ActionDetailsBuilder.BuildFrom(typeof(TestTurnHeatersOffCommand)));

        var found = catalog.TryGetActionDetails(-2, out var actionDetails);

        Assert.True(found);
        Assert.Equal(-2, actionDetails.Id);
    }

    [Fact]
    public void TryGetActionDetails_WithUnknownId_ReturnsFalse()
    {
        var catalog = new ActionCatalog();

        Assert.False(catalog.TryGetActionDetails(12345, out _));
    }

    [Fact]
    public void GetActionDetails_WithUnknownId_ThrowsKeyNotFoundException()
    {
        var catalog = new ActionCatalog();

        Assert.Throws<KeyNotFoundException>(() => catalog.GetActionDetails(12345));
    }
}
