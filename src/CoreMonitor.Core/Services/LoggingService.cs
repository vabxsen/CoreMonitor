using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CoreMonitor.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CoreMonitor.Core.Services;

public class LoggingService : ILoggingService
{
    private readonly IHardwareMonitorProvider _provider;
    private readonly ILogger<LoggingService> _logger;
    private CancellationTokenSource? _cts;
    private Task? _loggingTask;
    private string _outputFilePath = string.Empty;
    private int _intervalMs = 5000;

    public bool IsLogging { get; private set; }

    public LoggingService(IHardwareMonitorProvider provider, ILogger<LoggingService> logger)
    {
        _provider = provider;
        _logger = logger;
    }

    public void StartLogging(string outputFilePath, int intervalMs)
    {
        if (IsLogging) return;

        _outputFilePath = outputFilePath;
        _intervalMs = intervalMs;
        IsLogging = true;
        _cts = new CancellationTokenSource();
        _loggingTask = Task.Run(() => LoggingLoop(_cts.Token));
        _logger.LogInformation($"Started logging to {_outputFilePath}");
    }

    public void StopLogging()
    {
        if (!IsLogging) return;
        
        IsLogging = false;
        _cts?.Cancel();
        
        try { _loggingTask?.Wait(2000); } catch { }
        _cts?.Dispose();
        _cts = null;
        _logger.LogInformation("Stopped logging.");
    }

    private async Task LoggingLoop(CancellationToken token)
    {
        // Write header
        try
        {
            if (!File.Exists(_outputFilePath))
            {
                File.WriteAllText(_outputFilePath, "Timestamp,SensorId,SensorName,Value\n");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write log header.");
            return;
        }

        while (!token.IsCancellationRequested)
        {
            try
            {
                var sb = new StringBuilder();
                var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                
                var tree = _provider.GetHardwareTree();
                foreach (var hw in tree)
                {
                    LogHardwareRecursive(hw, sb, time);
                }

                File.AppendAllText(_outputFilePath, sb.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write log entry.");
            }

            try
            {
                await Task.Delay(_intervalMs, token);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }

    private void LogHardwareRecursive(CoreMonitor.Core.Models.HardwareItem hw, StringBuilder sb, string time)
    {
        foreach (var sensor in hw.Sensors)
        {
            if (sensor.CurrentValue.HasValue)
            {
                sb.AppendLine($"{time},{sensor.Id},{sensor.Name},{sensor.CurrentValue.Value}");
            }
        }

        foreach (var sub in hw.SubHardware)
        {
            LogHardwareRecursive(sub, sb, time);
        }
    }

    public void Dispose()
    {
        StopLogging();
    }
}
