using System;

namespace SecuritySystem.Core;

public class PerimeterSensor
{
    public event EventHandler<ThreatContext>? MotionDetected;

    public void TriggerMotion(ThreatContext context)
    {
        var snapshot = MotionDetected;
        if (snapshot == null) return;

        foreach (Delegate d in snapshot.GetInvocationList())
        {
            try
            {
                ((EventHandler<ThreatContext>)d)(this, context);
            }
            catch
            {
                // Захист від падіння застосунку при винятку в одному з обробників
            }
        }
    }
}
