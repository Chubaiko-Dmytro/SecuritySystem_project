using System;

namespace SecuritySystem.Core;

public class Camera : SecurityUnit
{
    public double MinVisibilityLimit { get; set; }
    public bool HasNightVision { get; set; }

    public Camera() { }

    public Camera(int id, string name, double minVisibilityLimit, bool hasNightVision)
        : base(id, name)
    {
        MinVisibilityLimit = Math.Max(0.1, minVisibilityLimit);
        HasNightVision = hasNightVision;
    }

    public override string CheckStatus() =>
        $"Камера (Поріг видимості: {MinVisibilityLimit}м, ІЧ: {(HasNightVision ? "Так" : "Ні")}).";

    public override bool CanRespondInContext(ThreatContext context)
    {
        if (!context.IsPowerAvailable && !HasNightVision)
            return false;

        if (context.VisibilityMeters < MinVisibilityLimit)
            return false;

        return true;
    }

    public override AlertResult ProcessThreat(ThreatContext context)
    {
        if (!CanRespondInContext(context))
        {
            string reason = !context.IsPowerAvailable && !HasNightVision
                ? $"Камера {Name} знеструмлена та не має нічного бачення."
                : $"Видимість ({context.VisibilityMeters}м) нижча за поріг чутливості камери {Name} ({MinVisibilityLimit}м).";

            return new AlertResult(
                IsAlertTriggered: false,
                SeverityScore: 0,
                Reason: reason
            );
        }

        int score = context.Time == TimeOfDay.Night ? 85 : 95;
        return new AlertResult(
            IsAlertTriggered: true,
            SeverityScore: score,
            Reason: $"Камера {Name} зафіксувала рух у кадрі під час загрози {context.Level}."
        );
    }
}
