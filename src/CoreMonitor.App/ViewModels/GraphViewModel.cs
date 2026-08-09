using CommunityToolkit.Mvvm.ComponentModel;
using CoreMonitor.Core.Models;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.ComponentModel;

namespace CoreMonitor.App.ViewModels;

public partial class GraphViewModel : ObservableObject, IDisposable
{
    private readonly HardwareSensor _sensor;
    private readonly LineSeries _series;
    
    [ObservableProperty]
    private PlotModel _plotModel;
    
    [ObservableProperty]
    private string _title;
    
    private DateTime _startTime;

    public GraphViewModel(HardwareSensor sensor)
    {
        _sensor = sensor;
        Title = $"{_sensor.HardwareName} - {_sensor.Name}";
        
        PlotModel = new PlotModel
        {
            Title = Title,
            Background = OxyColors.Transparent,
            TextColor = OxyColors.White,
            PlotAreaBorderColor = OxyColors.Gray
        };

        PlotModel.Axes.Add(new DateTimeAxis
        {
            Position = AxisPosition.Bottom,
            StringFormat = "HH:mm:ss",
            Title = "Time",
            TitleColor = OxyColors.LightGray,
            TicklineColor = OxyColors.Gray,
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColor.Parse("#333333")
        });

        PlotModel.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = "Value",
            TitleColor = OxyColors.LightGray,
            TicklineColor = OxyColors.Gray,
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColor.Parse("#333333")
        });

        _series = new LineSeries
        {
            Color = OxyColors.DodgerBlue,
            MarkerType = MarkerType.None,
            StrokeThickness = 2
        };

        PlotModel.Series.Add(_series);

        _startTime = DateTime.Now;
        
        _sensor.PropertyChanged += Sensor_PropertyChanged;
        
        // Add initial value if available
        if (_sensor.CurrentValue.HasValue)
        {
            AddDataPoint(DateTime.Now, _sensor.CurrentValue.Value);
        }
    }

    private void Sensor_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(HardwareSensor.CurrentValue) && _sensor.CurrentValue.HasValue)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                AddDataPoint(DateTime.Now, _sensor.CurrentValue.Value);
            });
        }
    }

    private void AddDataPoint(DateTime time, float value)
    {
        _series.Points.Add(DateTimeAxis.CreateDataPoint(time, value));
        
        // Keep only last 100 points
        if (_series.Points.Count > 100)
        {
            _series.Points.RemoveAt(0);
        }
        
        PlotModel.InvalidatePlot(true);
    }

    public void Dispose()
    {
        _sensor.PropertyChanged -= Sensor_PropertyChanged;
    }
}
