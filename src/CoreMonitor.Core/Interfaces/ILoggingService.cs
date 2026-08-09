using System;

namespace CoreMonitor.Core.Interfaces;

public interface ILoggingService : IDisposable
{
    bool IsLogging { get; }
    void StartLogging(string outputFilePath, int intervalMs);
    void StopLogging();
}
