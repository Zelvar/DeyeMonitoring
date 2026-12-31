using DeyeMonitor.Core.Modbus;

namespace DeyeMonitor.Core.Inverter;

/// <summary>Turns raw registers into values. Register map: docs/deye-modbus.md.</summary>
/// <param name="modbus">Connection to read from.</param>
/// <param name="energyScale">kWh per count of the energy counters; depends on inverter firmware (1 or 0.1).</param>
public sealed class DeyeInverter(ModbusTcpClient modbus, decimal energyScale)
{
    /// <exception cref="UnsupportedInverterException">The device is not a high-voltage three-phase hybrid.</exception>
    public async Task<InverterIdentity> IdentifyAsync(CancellationToken cancellationToken = default)
    {
        var block = await ReadAsync(0, 22, cancellationToken);
        var type = block.Unsigned(0);
        if (type is not (0x0006 or 0x0007 or 0x0008 or 0x0600 or 0x0601))
        {
            throw new UnsupportedInverterException(
                $"Inverter type 0x{type:X4} is not supported, only Deye high-voltage three-phase models are");
        }

        return new InverterIdentity(type, block.Text(3, 7), block.Signed32(20, 21) / 10);
    }

    public async Task<InverterSnapshot> ReadSnapshotAsync(CancellationToken cancellationToken = default)
    {
        // Both halves of every 32-bit value lie in the same block, so they come from the same request.
        var state = await ReadAsync(500, 558, cancellationToken);
        var battery = await ReadAsync(586, 609, cancellationToken);
        var power = await ReadAsync(625, 694, cancellationToken);

        var pv1 = power.Unsigned(672) * 10;
        var pv2 = power.Unsigned(673) * 10;
        var pv3 = power.Unsigned(674) * 10;

        return new InverterSnapshot
        {
            RunState = (RunState)state.Unsigned(500),
            Pv1PowerW = pv1,
            Pv2PowerW = pv2,
            Pv3PowerW = pv3,
            SolarPowerW = pv1 + pv2 + pv3,
            BatteryPowerW = battery.Signed(590) * 10,
            BatterySocPercent = battery.Unsigned(588),
            BatteryVoltageV = battery.Unsigned(587) * 0.1m,
            BatteryTemperatureC = (battery.Unsigned(586) - 1000) * 0.1m,
            GridPowerW = power.Signed32(625, 690),
            GridFrequencyHz = battery.Unsigned(609) * 0.01m,
            LoadPowerW = power.Signed32(653, 659),
            SolarTodayKwh = state.Unsigned(529) * energyScale,
            LoadTodayKwh = state.Unsigned(526) * energyScale,
            GridImportTodayKwh = state.Unsigned(520) * energyScale,
            GridExportTodayKwh = state.Unsigned(521) * energyScale,
            BatteryChargeTodayKwh = state.Unsigned(514) * energyScale,
            BatteryDischargeTodayKwh = state.Unsigned(515) * energyScale,
        };
    }

    private async Task<Block> ReadAsync(ushort first, ushort last, CancellationToken cancellationToken)
        => new(first, await modbus.ReadHoldingRegistersAsync(first, (ushort)(last - first + 1), cancellationToken));

    /// <summary>Registers of one request, addressed by their real register number.</summary>
    private readonly record struct Block(int First, ushort[] Values)
    {
        public ushort Unsigned(int register) => Values[register - First];

        public short Signed(int register) => unchecked((short)Unsigned(register));

        public int Signed32(int low, int high) => (Unsigned(high) << 16) | Unsigned(low);

        /// <summary>ASCII, two characters per register, high byte first.</summary>
        public string Text(int first, int last)
            => string.Concat(Values[(first - First)..(last - First + 1)].Select(v => $"{(char)(v >> 8)}{(char)(v & 0xFF)}"))
                .Trim('\0', ' ');
    }
}
