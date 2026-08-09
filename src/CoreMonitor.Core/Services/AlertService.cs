using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CoreMonitor.Core.Interfaces;
using CoreMonitor.Core.Models;

namespace CoreMonitor.Core.Services;

public class AlertService : IAlertService
{
    private readonly ConcurrentDictionary<string, AlertRule> _rules = new();

    public event EventHandler<AlertRule>? AlertTriggered;

    public void AddRule(AlertRule rule)
    {
        _rules[rule.SensorId] = rule;
    }

    public void RemoveRule(string sensorId)
    {
        _rules.TryRemove(sensorId, out _);
    }

    public void CheckRules(HardwareSensor sensor)
    {
        if (sensor.CurrentValue == null) return;
        
        if (_rules.TryGetValue(sensor.Id, out var rule))
        {
            bool isViolating = rule.TriggerIfAbove 
                ? sensor.CurrentValue.Value > rule.ThresholdValue 
                : sensor.CurrentValue.Value < rule.ThresholdValue;

            if (isViolating && !rule.IsTriggered)
            {
                rule.IsTriggered = true;
                AlertTriggered?.Invoke(this, rule);
            }
            else if (!isViolating && rule.IsTriggered)
            {
                rule.IsTriggered = false; // Reset when normal
            }
        }
    }
}
