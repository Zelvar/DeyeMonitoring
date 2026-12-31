using System.Globalization;
using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Monitoring;

namespace DeyeMonitor.Core.Dashboard;

/// <summary>Everything the window shows, as ready-made text. The window only binds to it.</summary>
public sealed record DashboardView(
    string Status,
    string Solar,
    string Battery,
    string Grid,
    string Load,
    bool IsStale)
{
    /// <summary>Smaller battery and grid powers are noise around zero.</summary>
    private const int IdleBelowW = 50;

    // Explicit, so the texts do not depend on the computer's settings.
    private static readonly CultureInfo Czech = CultureInfo.GetCultureInfo("cs-CZ");

    public static DashboardView From(ConnectionStatus status, InverterSnapshot? snapshot, string? error)
        => new(
            Status: error ?? status.ToString(),
            Solar: snapshot is null ? "-" : Kilowatts(snapshot.SolarPowerW),
            Battery: snapshot is null ? "-" : $"{Flow(snapshot.BatteryPowerW, "Discharging", "Charging")}, {snapshot.BatterySocPercent} %",
            Grid: snapshot is null ? "-" : Flow(snapshot.GridPowerW, "Importing", "Exporting"),
            Load: snapshot is null ? "-" : Kilowatts(snapshot.LoadPowerW),
            IsStale: status != ConnectionStatus.Connected);

    private static string Flow(int watts, string positive, string negative)
        => Math.Abs(watts) < IdleBelowW ? "Idle" : $"{(watts > 0 ? positive : negative)} {Kilowatts(Math.Abs(watts))}";

    private static string Kilowatts(int watts) => (watts / 1000m).ToString("0.00", Czech) + " kW";
}
