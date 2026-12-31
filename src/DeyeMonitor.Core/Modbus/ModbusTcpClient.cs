namespace DeyeMonitor.Core.Modbus;

/// <summary>
/// Minimal Modbus TCP client. Function code 3 (read holding registers) only:
/// the app cannot change inverter settings because no write code exists.
/// </summary>
public sealed class ModbusTcpClient : IDisposable
{
    public ModbusTcpClient(string host, int port, byte unitId, TimeSpan timeout)
    {
    }

    /// <exception cref="ModbusException">Any connection, timeout or protocol failure.</exception>
    public Task<ushort[]> ReadHoldingRegistersAsync(ushort start, ushort count, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("slice-01");

    public void Dispose()
    {
    }
}
