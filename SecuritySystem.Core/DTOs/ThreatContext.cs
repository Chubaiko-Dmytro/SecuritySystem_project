namespace SecuritySystem.Core;

public record ThreatContext(
    ThreatLevel Level,
    TimeOfDay Time,
    double VisibilityMeters,
    bool IsPowerAvailable);
