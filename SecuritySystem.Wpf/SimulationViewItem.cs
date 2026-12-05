namespace SecuritySystem.Wpf;

public class SimulationViewItem
{
    public string UnitName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string StatusColor { get; set; } = "#2E7D32"; // Зелений (#2E7D32) або Червоний (#D32F2F)
}
