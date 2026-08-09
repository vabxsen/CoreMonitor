using System;
using CoreMonitor.Core.Models;

namespace CoreMonitor.Core.Interfaces;

public interface IAlertService
{
    void AddRule(AlertRule rule);
    void RemoveRule(string sensorId);
    void CheckRules(HardwareSensor sensor);
    event EventHandler<AlertRule> AlertTriggered;
}
