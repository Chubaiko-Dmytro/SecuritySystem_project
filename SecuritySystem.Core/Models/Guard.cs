using System;

namespace SecuritySystem.Core;

public class Guard : SecurityUnit
{
    public int ExperienceYears { get; set; }
    public bool IsOnBreak { get; set; }

    public Guard() { }

    public Guard(int id, string name, int experienceYears, bool isOnBreak = false)
        : base(id, name)
    {
        ExperienceYears = Math.Max(0, experienceYears);
        IsOnBreak = isOnBreak;
    }

    public override string CheckStatus() =>
        $"Охоронець (Досвід: {ExperienceYears} р.), {(IsOnBreak ? "на перерві" : "на чергуванні")}.";

    public override bool CanRespondInContext(ThreatContext context)
    {
        // Якщо охоронець на перерві, він реагує лише на критичну загрозу
        if (IsOnBreak && context.Level < ThreatLevel.Critical)
            return false;

        return true;
    }

    public override AlertResult ProcessThreat(ThreatContext context)
    {
        if (!CanRespondInContext(context))
        {
            return new AlertResult(
                IsAlertTriggered: false,
                SeverityScore: 0,
                Reason: $"Охоронець {Name} на перерві і не реагує на загрозу рівня {context.Level}."
            );
        }

        int score = Math.Min(100, (int)context.Level * 25 + ExperienceYears * 2);
        return new AlertResult(
            IsAlertTriggered: true,
            SeverityScore: score,
            Reason: $"Охоронець {Name} зафіксував загрозу рівня {context.Level} та підняв тривогу."
        );
    }
}
