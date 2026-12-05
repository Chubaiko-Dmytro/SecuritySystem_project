using System;

namespace SecuritySystem.Core;

public class Dog : SecurityUnit
{
    private int _fatiguePercent;
    public int FatiguePercent
    {
        get => _fatiguePercent;
        set => _fatiguePercent = Math.Clamp(value, 0, 100);
    }

    public bool IsTrainedForNight { get; set; }

    public Dog() { }

    public Dog(int id, string name, int fatiguePercent, bool isTrainedForNight)
        : base(id, name)
    {
        FatiguePercent = fatiguePercent;
        IsTrainedForNight = isTrainedForNight;
    }

    public override string CheckStatus() =>
        $"Службовий собака (Втома: {FatiguePercent}%, Нічна підготовка: {(IsTrainedForNight ? "Так" : "Ні")}).";

    public override bool CanRespondInContext(ThreatContext context)
    {
        if (FatiguePercent > 80)
            return false;

        if (context.Time == TimeOfDay.Night && !IsTrainedForNight && context.Level < ThreatLevel.High)
            return false;

        return true;
    }

    public override AlertResult ProcessThreat(ThreatContext context)
    {
        if (!CanRespondInContext(context))
        {
            bool isFatigued = FatiguePercent > 80;
            return new AlertResult(
                IsAlertTriggered: false,
                SeverityScore: isFatigued ? 0 : 15,
                Reason: isFatigued
                    ? $"Собака {Name} занадто виснажений (втома {FatiguePercent}%) і проігнорував загрозу."
                    : $"Собака {Name} дезорієнтований у темряві без спеціальної нічної підготовки."
            );
        }

        int score = 90 - (FatiguePercent / 2);
        return new AlertResult(
            IsAlertTriggered: true,
            SeverityScore: score,
            Reason: $"Собака {Name} відчув порушника за шумом та підняв тривогу."
        );
    }
}
