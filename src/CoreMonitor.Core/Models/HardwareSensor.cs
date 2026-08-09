using CoreMonitor.Core.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace CoreMonitor.Core.Models;

public partial class HardwareSensor : ObservableObject
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string HardwareId { get; set; } = string.Empty;
    public string HardwareName { get; set; } = string.Empty;
    public SensorType SensorType { get; set; }
    public string Unit { get; set; } = string.Empty;
    
    [ObservableProperty]
    private float? _currentValue;
    
    [ObservableProperty]
    private float? _minimumValue;
    
    [ObservableProperty]
    private float? _maximumValue;
    
    [ObservableProperty]
    private bool _isAvailable;

    [ObservableProperty]
    private bool _isVisible = true;

    [ObservableProperty]
    private string _status = "Normal";

    public bool IsEnabled { get; set; }
    
    public float? WarningThreshold { get; set; }
    public float? CriticalThreshold { get; set; }
    public DateTime LastUpdated { get; set; }
    public string Description { get; set; } = string.Empty;
}
