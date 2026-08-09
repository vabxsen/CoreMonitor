using CoreMonitor.App.ViewModels;
using System.Windows;

namespace CoreMonitor.App;

public partial class GraphWindow : Window
{
    public GraphWindow(GraphViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        
        this.Closed += (s, e) => 
        {
            viewModel.Dispose();
        };
    }
}
