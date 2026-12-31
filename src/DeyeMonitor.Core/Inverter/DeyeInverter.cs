using DeyeMonitor.Core.Modbus;

namespace DeyeMonitor.Core.Inverter;

/// <summary>Turns raw registers into values. Register map: docs/deye-modbus.md.</summary>
public sealed class DeyeInverter
{
    /// <param name="modbus">Connection to read from.</param>
    /// <param name="energyScale">kWh per count of the energy counters; depends on inverter firmware (1 or 0.1).</param>
    public DeyeInverter(ModbusTcpClient modbus, decimal energyScale)
    {
    }

    /// <exception cref="UnsupportedInverterException">The device is not a high-voltage three-phase hybrid.</exception>
    public Task<InverterIdentity> IdentifyAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException("slice-02");

    public Task<InverterSnapshot> ReadSnapshotAsync(CancellationToken cancellationToken = default)
        => throw new NotImplementedException("slice-02");
}
