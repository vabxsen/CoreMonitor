using System;
using System.Collections.Generic;
using CoreMonitor.Core.Enums;
using CoreMonitor.Core.Interfaces;
using CoreMonitor.Core.Models;
using LibreHardwareMonitor.Hardware;

namespace CoreMonitor.Infrastructure.LibreHardwareMonitor;

public class LibreHardwareMonitorProvider : IHardwareMonitorProvider
{
    private readonly Computer _computer;
    private readonly IAlertService _alertService;
    private readonly List<HardwareItem> _hardwareTree = new();
    private readonly Dictionary<string, HardwareSensor> _sensorMap = new();

    public LibreHardwareMonitorProvider(IAlertService alertService)
    {
        _alertService = alertService;
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsControllerEnabled = true,
            IsNetworkEnabled = true,
            IsStorageEnabled = true,
            IsBatteryEnabled = true
        };
    }

    public void Initialize()
    {
        _computer.Open();
        
        // Build the initial tree and map sensors
        _hardwareTree.Clear();
        _sensorMap.Clear();
        foreach (var hardware in _computer.Hardware)
        {
            _hardwareTree.Add(MapHardware(hardware));
        }
    }

    public IList<HardwareItem> GetHardwareTree()
    {
        return _hardwareTree;
    }

    public void UpdateSensors()
    {
        foreach (var hardware in _computer.Hardware)
        {
            hardware.Update();
            UpdateSubHardwareSensors(hardware);
        }
    }

    private void UpdateSubHardwareSensors(IHardware hardware)
    {
        foreach (var sensor in hardware.Sensors)
        {
            var id = sensor.Identifier.ToString();
            if (_sensorMap.TryGetValue(id, out var hardwareSensor))
            {
                hardwareSensor.CurrentValue = sensor.Value;
                
                if (sensor.Value.HasValue)
                {
                    if (hardwareSensor.MinimumValue == null || sensor.Value.Value < hardwareSensor.MinimumValue.Value)
                        hardwareSensor.MinimumValue = sensor.Value.Value;

                    if (hardwareSensor.MaximumValue == null || sensor.Value.Value > hardwareSensor.MaximumValue.Value)
                        hardwareSensor.MaximumValue = sensor.Value.Value;
                        
                    hardwareSensor.IsAvailable = true;
                }
                else
                {
                    hardwareSensor.IsAvailable = false;
                }
                hardwareSensor.LastUpdated = DateTime.Now;
                
                _alertService.CheckRules(hardwareSensor);
            }
        }

        foreach (var sub in hardware.SubHardware)
        {
            sub.Update();
            UpdateSubHardwareSensors(sub);
        }
    }

    private HardwareItem MapHardware(IHardware hardware)
    {
        var item = new HardwareItem
        {
            Id = hardware.Identifier.ToString(),
            Name = hardware.Name,
            Type = MapHardwareType(hardware.HardwareType)
        };

        foreach (var sub in hardware.SubHardware)
        {
            item.SubHardware.Add(MapHardware(sub));
        }

        foreach (var sensor in hardware.Sensors)
        {
            var hardwareSensor = MapSensor(sensor, hardware);
            item.Sensors.Add(hardwareSensor);
            _sensorMap[hardwareSensor.Id] = hardwareSensor;
        }

        return item;
    }

    private HardwareSensor MapSensor(ISensor sensor, IHardware parent)
    {
        return new HardwareSensor
        {
            Id = sensor.Identifier.ToString(),
            Name = sensor.Name,
            DisplayName = sensor.Name,
            HardwareId = parent.Identifier.ToString(),
            HardwareName = parent.Name,
            SensorType = MapSensorType(sensor.SensorType),
            CurrentValue = sensor.Value,
            MinimumValue = sensor.Value,
            MaximumValue = sensor.Value,
            IsAvailable = sensor.Value.HasValue,
            IsEnabled = true,
            LastUpdated = DateTime.Now
        };
    }

    private CoreMonitor.Core.Enums.HardwareType MapHardwareType(global::LibreHardwareMonitor.Hardware.HardwareType type)
    {
        return type switch
        {
            global::LibreHardwareMonitor.Hardware.HardwareType.Motherboard => CoreMonitor.Core.Enums.HardwareType.Motherboard,
            global::LibreHardwareMonitor.Hardware.HardwareType.SuperIO => CoreMonitor.Core.Enums.HardwareType.SuperIO,
            global::LibreHardwareMonitor.Hardware.HardwareType.Cpu => CoreMonitor.Core.Enums.HardwareType.CPU,
            global::LibreHardwareMonitor.Hardware.HardwareType.GpuNvidia => CoreMonitor.Core.Enums.HardwareType.GPU,
            global::LibreHardwareMonitor.Hardware.HardwareType.GpuAmd => CoreMonitor.Core.Enums.HardwareType.GPU,
            global::LibreHardwareMonitor.Hardware.HardwareType.GpuIntel => CoreMonitor.Core.Enums.HardwareType.GPU,
            global::LibreHardwareMonitor.Hardware.HardwareType.Memory => CoreMonitor.Core.Enums.HardwareType.Memory,
            global::LibreHardwareMonitor.Hardware.HardwareType.Storage => CoreMonitor.Core.Enums.HardwareType.Storage,
            global::LibreHardwareMonitor.Hardware.HardwareType.Network => CoreMonitor.Core.Enums.HardwareType.Network,
            global::LibreHardwareMonitor.Hardware.HardwareType.Battery => CoreMonitor.Core.Enums.HardwareType.Battery,
            global::LibreHardwareMonitor.Hardware.HardwareType.Cooler => CoreMonitor.Core.Enums.HardwareType.Cooler,
            _ => CoreMonitor.Core.Enums.HardwareType.Other
        };
    }

    private CoreMonitor.Core.Enums.SensorType MapSensorType(global::LibreHardwareMonitor.Hardware.SensorType type)
    {
        return type switch
        {
            global::LibreHardwareMonitor.Hardware.SensorType.Voltage => CoreMonitor.Core.Enums.SensorType.Voltage,
            global::LibreHardwareMonitor.Hardware.SensorType.Clock => CoreMonitor.Core.Enums.SensorType.Clock,
            global::LibreHardwareMonitor.Hardware.SensorType.Temperature => CoreMonitor.Core.Enums.SensorType.Temperature,
            global::LibreHardwareMonitor.Hardware.SensorType.Load => CoreMonitor.Core.Enums.SensorType.Load,
            global::LibreHardwareMonitor.Hardware.SensorType.Fan => CoreMonitor.Core.Enums.SensorType.Fan,
            global::LibreHardwareMonitor.Hardware.SensorType.Flow => CoreMonitor.Core.Enums.SensorType.Other,
            global::LibreHardwareMonitor.Hardware.SensorType.Control => CoreMonitor.Core.Enums.SensorType.Control,
            global::LibreHardwareMonitor.Hardware.SensorType.Level => CoreMonitor.Core.Enums.SensorType.Level,
            global::LibreHardwareMonitor.Hardware.SensorType.Power => CoreMonitor.Core.Enums.SensorType.Power,
            global::LibreHardwareMonitor.Hardware.SensorType.Data => CoreMonitor.Core.Enums.SensorType.Data,
            global::LibreHardwareMonitor.Hardware.SensorType.SmallData => CoreMonitor.Core.Enums.SensorType.SmallData,
            global::LibreHardwareMonitor.Hardware.SensorType.Throughput => CoreMonitor.Core.Enums.SensorType.Throughput,
            global::LibreHardwareMonitor.Hardware.SensorType.Energy => CoreMonitor.Core.Enums.SensorType.Energy,
            _ => CoreMonitor.Core.Enums.SensorType.Other
        };
    }

    public void Dispose()
    {
        _computer.Close();
    }
}
