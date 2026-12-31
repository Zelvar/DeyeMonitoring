using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DeyeMonitor.Core.Dashboard;
using DeyeMonitor.Core.Monitoring;
using DeyeMonitor.Core.Settings;

namespace DeyeMonitor.Desktop;

public partial class MainWindow : Window
{
    private readonly SettingsStore _store = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create),
        "DeyeMonitor",
        "settings.json"));

    private AppSettings _settings = new();
    private InverterMonitor? _monitor;
    private CancellationTokenSource? _stop;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = DashboardView.From(ConnectionStatus.Disconnected, null, "Not configured");
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _settings = _store.Load();
        if (_settings.Validate().Count == 0)
        {
            StartMonitoring();
        }
        else
        {
            await EditSettingsAsync();
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        StopMonitoring();
        base.OnClosed(e);
    }

    private async void OnSettingsClick(object? sender, RoutedEventArgs e) => await EditSettingsAsync();

    private async Task EditSettingsAsync()
    {
        if (await new SettingsDialog(_settings).ShowDialog<AppSettings?>(this) is not { } edited)
        {
            return;
        }

        _settings = edited;
        _store.Save(edited);
        StartMonitoring();
    }

    private void StartMonitoring()
    {
        StopMonitoring();
        var monitor = new InverterMonitor(_settings);
        var stop = new CancellationTokenSource();
        _monitor = monitor;
        _stop = stop;
        monitor.Updated += (_, _) => Dispatcher.UIThread.Post(() => Show(monitor));
        Show(monitor);
        _ = Task.Run(async () =>
        {
            using (monitor)
            {
                await monitor.RunAsync(stop.Token);
            }
        });
    }

    private void StopMonitoring()
    {
        _stop?.Cancel();
        _stop = null;
        _monitor = null;
    }

    private void Show(InverterMonitor monitor)
    {
        // An update of a monitor replaced meanwhile may still be on its way.
        if (monitor != _monitor)
        {
            return;
        }

        DataContext = DashboardView.From(monitor.Status, monitor.LastSnapshot, monitor.LastError);
        LastRead.Text = monitor.LastReadAt is { } at ? $"Last reading {at.LocalDateTime:d. M. yyyy HH:mm:ss}" : "";
    }
}
