using System;
using System.Collections.Generic;
using CoreMonitor.Core.Models;

namespace CoreMonitor.Core.Interfaces;

public interface IHardwareMonitorProvider : IDisposable
{
    /// <summary>
    /// Initializes the hardware provider and starts hardware detection.
    /// </summary>
    void Initialize();
    
    /// <summary>
    /// Refreshes and updates all sensor values.
    /// </summary>
    void UpdateSensors();

    /// <summary>
    /// Gets the detected hardware tree.
    /// </summary>
    IList<HardwareItem> GetHardwareTree();
}
