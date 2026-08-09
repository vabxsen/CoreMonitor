using System;
using System.Threading;
using System.Threading.Tasks;

namespace CoreMonitor.Core.Interfaces;

public interface IMonitoringService : IDisposable
{
    bool IsRunning { get; }
    bool IsPaused { get; }
    int PollingIntervalMs { get; set; }
    
    void StartMonitoring();
    void StopMonitoring();
    void PauseMonitoring();
    void ResumeMonitoring();
}
