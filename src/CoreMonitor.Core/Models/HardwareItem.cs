using CoreMonitor.Core.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;

namespace CoreMonitor.Core.Models;

public partial class HardwareItem : ObservableObject
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public HardwareType Type { get; set; }
    
    [ObservableProperty]
    private bool _isVisible = true;
    
    public List<HardwareItem> SubHardware { get; set; } = new();
    public List<HardwareSensor> Sensors { get; set; } = new();

    public System.Collections.Generic.IEnumerable<object> Children 
    {
        get 
        {
            foreach (var item in SubHardware) yield return item;
            foreach (var item in Sensors) yield return item;
        }
    }
}
