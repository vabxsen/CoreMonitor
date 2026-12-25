# CoreMonitor

See every sensor in your Windows PC, live.

CoreMonitor reads the sensors inside your computer and lists them by part, with the current, lowest and highest value of each. It can draw any sensor as a graph and write everything to a file.

## Features

- **All your hardware in one list:** processor, graphics card, memory, motherboard, drives, network, battery and controllers.
- **Many kinds of reading:** temperature, voltage, fan speed, clock speed, load, power, data and more, updated every second.
- **Lowest and highest values** for each sensor since the app started.
- **Search and filter** by name or by type, such as only temperatures.
- **Live graphs:** press 📈 beside a sensor to open its graph in a new window.
- **Logging:** *Start Logging* writes every sensor to `CoreMonitor_Log.csv` in your Documents folder every 5 seconds.
- **Runs in the tray:** closing the window keeps CoreMonitor running. To quit, right-click its tray icon and choose *Exit*.

## Run it

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/vabxsen/CoreMonitor.git
cd CoreMonitor
dotnet run --project src/CoreMonitor.App
```

If some processor or motherboard sensors are missing, try running it as administrator. Windows doesn't let ordinary apps read all of them.

## How it's built

| Project | What it does |
| --- | --- |
| `CoreMonitor.App` | The window, graphs and tray icon (WPF) |
| `CoreMonitor.Core` | Monitoring, logging and alert logic |
| `CoreMonitor.Infrastructure` | Reads the hardware through LibreHardwareMonitor |
| `CoreMonitor.Tests` | Set up for tests, with none written yet |

Made with C#, .NET 10, WPF, [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor), [OxyPlot](https://github.com/oxyplot/oxyplot) and the MVVM Community Toolkit.

## Not finished yet

The code can already warn you when a sensor goes above or below a limit, but there's no screen for setting those limits yet.

---

Made by [Vaibhav Sen](https://vabxsen.vercel.app)
