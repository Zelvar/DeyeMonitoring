using Avalonia.Controls;
using Avalonia.Interactivity;
using DeyeMonitor.Core.Settings;

namespace DeyeMonitor.Desktop;

/// <summary>Returns the edited settings, or null when cancelled. Only valid settings can be saved.</summary>
public partial class SettingsDialog : Window
{
    /// <summary>For the XAML previewer.</summary>
    public SettingsDialog()
        : this(new AppSettings())
    {
    }

    public SettingsDialog(AppSettings settings)
    {
        InitializeComponent();
        HostBox.Text = settings.Host;
        PortBox.Value = settings.Port;
        UnitIdBox.Value = settings.UnitId;
        PollSecondsBox.Value = settings.PollSeconds;
        TimeoutSecondsBox.Value = settings.TimeoutSeconds;
        EnergyScaleBox.Value = settings.EnergyScale;
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) => Close(null);

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        // An empty box counts as 0, which Validate() refuses.
        var edited = new AppSettings
        {
            Host = HostBox.Text?.Trim() ?? "",
            Port = (int)(PortBox.Value ?? 0),
            UnitId = (int)(UnitIdBox.Value ?? 0),
            PollSeconds = (int)(PollSecondsBox.Value ?? 0),
            TimeoutSeconds = (int)(TimeoutSecondsBox.Value ?? 0),
            EnergyScale = EnergyScaleBox.Value ?? 0,
        };

        var invalid = edited.Validate();
        if (invalid.Count == 0)
        {
            Close(edited);
            return;
        }

        Problem.Text = $"Please check: {string.Join(", ", invalid)}";
        Problem.IsVisible = true;
    }
}
