using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Modbus;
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
    private readonly ModbusTcpClient _modbus;
    private readonly DeyeInverter _inverter;
    private readonly TimeSpan _pollInterval;
    private bool _identified;

    public InverterMonitor(AppSettings settings)
    {
        _modbus = new ModbusTcpClient(
            settings.Host, settings.Port, (byte)settings.UnitId, TimeSpan.FromSeconds(settings.TimeoutSeconds));
        _inverter = new DeyeInverter(_modbus, settings.EnergyScale);
        _pollInterval = TimeSpan.FromSeconds(settings.PollSeconds);
    }

    /// <summary>Raised after every poll, on the polling thread.</summary>
    public event EventHandler? Updated;

    public ConnectionStatus Status { get; private set; } = ConnectionStatus.Connecting;
    public InverterIdentity? Identity { get; private set; }
    public InverterSnapshot? LastSnapshot { get; private set; }
    public DateTimeOffset? LastReadAt { get; private set; }
    public string? LastError { get; private set; }

    public async Task PollOnceAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Again after every failure: another device may answer at the address by then.
            if (!_identified)
            {
                Identity = await _inverter.IdentifyAsync(cancellationToken);
                _identified = true;
            }

            LastSnapshot = await _inverter.ReadSnapshotAsync(cancellationToken);
            LastReadAt = DateTimeOffset.Now;
            LastError = null;
            Status = ConnectionStatus.Connected;
        }
        catch (Exception e) when (e is ModbusException or UnsupportedInverterException)
        {
            _identified = false;
            LastError = e.Message;
            Status = ConnectionStatus.Disconnected;
        }

        Updated?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Polls every AppSettings.PollSeconds; completes normally when cancelled.</summary>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                await PollOnceAsync(cancellationToken);
                await Task.Delay(_pollInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Stopped.
        }
    }

    public void Dispose() => _modbus.Dispose();
}
