using System;
using System.Threading.Tasks;
using SecuritySystem.Core;
using Xunit;

namespace SecuritySystem.Tests;

public class SecurityUnitTests
{
    [Fact]
    public void Guard_WhenNotOnBreak_TriggersAlertSuccessfully()
    {
        var guard = new Guard(1, "Олексій", experienceYears: 5, isOnBreak: false);
        var context = new ThreatContext(ThreatLevel.High, TimeOfDay.Day, 50.0, true);

        var result = guard.ProcessThreat(context);

        Assert.True(result.IsAlertTriggered);
        Assert.True(result.SeverityScore > 0);
    }

    [Fact]
    public void Dog_WhenFatigueExactly80_CanRespond()
    {
        var dog = new Dog(2, "Рекс", fatiguePercent: 80, isTrainedForNight: true);
        var context = new ThreatContext(ThreatLevel.High, TimeOfDay.Night, 10.0, true);

        bool canRespond = dog.CanRespondInContext(context);

        Assert.True(canRespond);
    }

    [Fact]
    public void Dog_WhenFatigueIs81_CannotRespond()
    {
        var dog = new Dog(3, "Бім", fatiguePercent: 81, isTrainedForNight: true);
        var context = new ThreatContext(ThreatLevel.High, TimeOfDay.Night, 10.0, true);

        bool canRespond = dog.CanRespondInContext(context);
        var result = dog.ProcessThreat(context);

        Assert.False(canRespond);
        Assert.False(result.IsAlertTriggered);
    }

    [Fact]
    public void Camera_WhenVisibilityIsBelowLimit_DoesNotTriggerAlert()
    {
        var camera = new Camera(4, "Cam-South", minVisibilityLimit: 10.0, hasNightVision: false);
        var context = new ThreatContext(ThreatLevel.Low, TimeOfDay.Day, VisibilityMeters: 5.0, true);

        Assert.False(camera.CanRespondInContext(context));
        var result = camera.ProcessThreat(context);
        Assert.False(result.IsAlertTriggered);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void SecurityUnit_WhenIdIsZeroOrNegative_ThrowsArgumentException(int invalidId)
    {
        Assert.Throws<ArgumentException>(() => new Guard(invalidId, "Петро", 3));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SecurityUnit_WhenNameIsEmptyOrNull_ThrowsArgumentException(string? invalidName)
    {
        Assert.Throws<ArgumentException>(() => new Dog(10, invalidName!, 20, true));
    }

    [Fact]
    public async Task Repository_CrudOperations_WorkCorrectlyInMemory()
    {
        var repo = new SecurityUnitRepository();
        var guard = new Guard(1, "Тарас", 4);

        await repo.AddAsync(guard);
        var fetched = await repo.GetByIdAsync(1);
        Assert.NotNull(fetched);
        Assert.Equal("Тарас", fetched.Name);

        await repo.RemoveAsync(1);
        var afterRemove = await repo.GetByIdAsync(1);
        Assert.Null(afterRemove);
    }
}
