namespace CoreMonitor.Core.Models;

public class AlertRule
{
    public string SensorId { get; set; } = string.Empty;
    public string SensorName { get; set; } = string.Empty;
    public float ThresholdValue { get; set; }
    public bool TriggerIfAbove { get; set; }
    public bool IsTriggered { get; set; }
}
