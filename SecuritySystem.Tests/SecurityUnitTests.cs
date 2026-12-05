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
        // 1. Нормальний вхід: Охоронець не на перерві реагує на загрозу
        var guard = new Guard(1, "Олексій", experienceYears: 5, isOnBreak: false);
        var context = new ThreatContext(ThreatLevel.High, TimeOfDay.Day, 50.0, true);

        var result = guard.ProcessThreat(context);

        Assert.True(result.IsAlertTriggered);
        Assert.True(result.SeverityScore > 0);
    }

    [Fact]
    public void Dog_WhenFatigueExactly80_CanRespond()
    {
        // 2. Граничний випадок: Собака з втомою рівно 80% все ще може зреагувати
        var dog = new Dog(2, "Рекс", fatiguePercent: 80, isTrainedForNight: true);
        var context = new ThreatContext(ThreatLevel.High, TimeOfDay.Night, 10.0, true);

        bool canRespond = dog.CanRespondInContext(context);

        Assert.True(canRespond);
    }

    [Fact]
    public void Dog_WhenFatigueIs81_CannotRespond()
    {
        // 3. Граничний випадок: Втома 81% призводить до блокування реакції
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
        // 4. Граничний випадок для камери: видимість нижча за поріг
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
        // 5. Некоректний вхід: ID <= 0
        Assert.Throws<ArgumentException>(() => new Guard(invalidId, "Петро", 3));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SecurityUnit_WhenNameIsEmptyOrNull_ThrowsArgumentException(string? invalidName)
    {
        // 6. Некоректний вхід: пусте ім'я
        Assert.Throws<ArgumentException>(() => new Dog(10, invalidName!, 20, true));
    }

    [Fact]
    public async Task Repository_CrudOperations_WorkCorrectlyInMemory()
    {
        // 7. Тест In-Memory репозиторію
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
