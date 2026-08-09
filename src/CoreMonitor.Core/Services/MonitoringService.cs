using System;
using System.Threading;
using System.Threading.Tasks;
using CoreMonitor.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CoreMonitor.Core.Services;

public class MonitoringService : IMonitoringService
{
    private readonly IHardwareMonitorProvider _hardwareProvider;
    private readonly ILogger<MonitoringService> _logger;
    private CancellationTokenSource? _cts;
    private Task? _monitoringTask;
    
    public bool IsRunning { get; private set; }
    public bool IsPaused { get; private set; }
    public int PollingIntervalMs { get; set; } = 1000;

    public MonitoringService(IHardwareMonitorProvider hardwareProvider, ILogger<MonitoringService> logger)
    {
        _hardwareProvider = hardwareProvider;
        _logger = logger;
    }

    public void StartMonitoring()
    {
        if (IsRunning) return;
        
        _logger.LogInformation("Starting monitoring engine...");
        _hardwareProvider.Initialize();
        
        IsRunning = true;
        IsPaused = false;
        _cts = new CancellationTokenSource();
        _monitoringTask = Task.Run(() => MonitoringLoop(_cts.Token));
    }

    public void StopMonitoring()
    {
        if (!IsRunning) return;
        
        _logger.LogInformation("Stopping monitoring engine...");
        IsRunning = false;
        _cts?.Cancel();
        
        try
        {
            _monitoringTask?.Wait(2000); // Wait for graceful shutdown
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error waiting for monitoring task to stop.");
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
        }
    }

    public void PauseMonitoring()
    {
        IsPaused = true;
        _logger.LogInformation("Monitoring paused.");
    }

    public void ResumeMonitoring()
    {
        IsPaused = false;
        _logger.LogInformation("Monitoring resumed.");
    }

    private async Task MonitoringLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                if (!IsPaused)
                {
                    _hardwareProvider.UpdateSensors();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sensors in monitoring loop.");
            }
            
            try
            {
                await Task.Delay(PollingIntervalMs, token);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }

    public void Dispose()
    {
        StopMonitoring();
    }
}
