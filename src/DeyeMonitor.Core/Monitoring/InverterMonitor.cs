using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Settings;

namespace DeyeMonitor.Core.Monitoring;

public enum ConnectionStatus
{
    Connecting,
    Connected,
    Disconnected,
}

/// <summary>
/// Polls the inverter and remembers the last good reading.
/// Read failures become state (Status and LastError); they are never thrown at the UI.
/// </summary>
public sealed class InverterMonitor : IDisposable
{
    public InverterMonitor(AppSettings settings)
    {
    }

    /// <summary>Raised after every poll, on the polling thread.</summary>
    public event EventHandler? Updated
    {
        add => throw new NotImplementedException("slice-03");
        remove => throw new NotImplementedException("slice-03");
    }

    public ConnectionStatus Status => throw new NotImplementedException("slice-03");
    public InverterIdentity? Identity => throw new NotImplementedException("slice-03");
    public InverterSnapshot? LastSnapshot => throw new NotImplementedException("slice-03");
    public DateTimeOffset? LastReadAt => throw new NotImplementedException("slice-03");
    public string? LastError => throw new NotImplementedException("slice-03");

    public Task PollOnceAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException("slice-03");

    /// <summary>Polls every AppSettings.PollSeconds; completes normally when cancelled.</summary>
    public Task RunAsync(CancellationToken cancellationToken)
        => throw new NotImplementedException("slice-03");

    public void Dispose()
    {
    }
}
