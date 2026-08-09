using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoreMonitor.Core.Enums;
using CoreMonitor.Core.Interfaces;
using CoreMonitor.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CoreMonitor.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IMonitoringService _monitoringService;
    private readonly IHardwareMonitorProvider _hardwareProvider;
    private readonly ILoggingService _loggingService;
    private readonly IAlertService _alertService;

    [ObservableProperty]
    private string _windowTitle = "CoreMonitor";

    [ObservableProperty]
    private string _statusMessage = "Monitoring hardware in real-time.";

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedFilterType = "All";

    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedFilterTypeChanged(string value) => ApplyFilters();

    [RelayCommand]
    private void ShowGraph(HardwareSensor? sensor)
    {
        if (sensor != null)
        {
            var graphViewModel = new GraphViewModel(sensor);
            var graphWindow = new GraphWindow(graphViewModel);
            graphWindow.Show();
        }
    }

    [RelayCommand]
    private void StartLogging()
    {
        var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CoreMonitor_Log.csv");
        _loggingService.StartLogging(path, 5000);
        StatusMessage = $"Logging to {path}";
    }

    [RelayCommand]
    private void StopLogging()
    {
        _loggingService.StopLogging();
        StatusMessage = "Logging stopped.";
    }

    public ObservableCollection<HardwareItem> HardwareTree { get; } = new();
    public ObservableCollection<string> FilterTypes { get; } = new();

    public event EventHandler<AlertRule>? AlertTriggeredEvent;

    public MainWindowViewModel(IMonitoringService monitoringService, IHardwareMonitorProvider hardwareProvider, ILoggingService loggingService, IAlertService alertService)
    {
        _monitoringService = monitoringService;
        _hardwareProvider = hardwareProvider;
        _loggingService = loggingService;
        _alertService = alertService;

        _alertService.AlertTriggered += (s, e) => 
        {
            AlertTriggeredEvent?.Invoke(this, e);
        };

        Initialize();
    }

    private void Initialize()
    {
        FilterTypes.Add("All");
        foreach (var type in Enum.GetNames(typeof(SensorType)))
        {
            FilterTypes.Add(type);
        }

        _monitoringService.StartMonitoring();

        var items = _hardwareProvider.GetHardwareTree();
        foreach (var item in items)
        {
            HardwareTree.Add(item);
        }
    }

    private void ApplyFilters()
    {
        bool hasSearchText = !string.IsNullOrWhiteSpace(SearchText);
        string lowerSearchText = SearchText?.ToLowerInvariant() ?? "";
        
        bool isFilterAll = SelectedFilterType == "All";
        SensorType filterType = SensorType.Other;
        if (!isFilterAll)
        {
            Enum.TryParse(SelectedFilterType, out filterType);
        }

        foreach (var hardware in HardwareTree)
        {
            FilterHardwareRecursive(hardware, hasSearchText, lowerSearchText, isFilterAll, filterType);
        }
    }

    private bool FilterHardwareRecursive(HardwareItem item, bool hasSearchText, string lowerSearchText, bool isFilterAll, SensorType filterType)
    {
        bool anyChildVisible = false;

        foreach (var sensor in item.Sensors)
        {
            bool matchesSearch = !hasSearchText || sensor.Name.ToLowerInvariant().Contains(lowerSearchText);
            bool matchesType = isFilterAll || sensor.SensorType == filterType;
            
            sensor.IsVisible = matchesSearch && matchesType;
            if (sensor.IsVisible) anyChildVisible = true;
        }

        foreach (var sub in item.SubHardware)
        {
            bool subVisible = FilterHardwareRecursive(sub, hasSearchText, lowerSearchText, isFilterAll, filterType);
            if (subVisible) anyChildVisible = true;
        }

        // If the hardware matches the search text, we can show it even if no sensors match directly (though usually we want to see sensors).
        bool hardwareMatchesSearch = hasSearchText && item.Name.ToLowerInvariant().Contains(lowerSearchText);
        if (hardwareMatchesSearch && isFilterAll)
        {
            anyChildVisible = true;
        }

        item.IsVisible = anyChildVisible;
        return anyChildVisible;
    }
}
