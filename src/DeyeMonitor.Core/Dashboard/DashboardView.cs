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
    public static DashboardView From(ConnectionStatus status, InverterSnapshot? snapshot, string? error)
        => throw new NotImplementedException("slice-05");
}
