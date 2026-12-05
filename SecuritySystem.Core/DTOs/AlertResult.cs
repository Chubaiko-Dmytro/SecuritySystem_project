namespace SecuritySystem.Core;

public record AlertResult(
    bool IsAlertTriggered,
    int SeverityScore,
    string Reason);
