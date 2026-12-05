namespace SecuritySystem.Core;

public interface IAlertable
{
    bool CanRespondInContext(ThreatContext context);
    AlertResult ProcessThreat(ThreatContext context);
}
