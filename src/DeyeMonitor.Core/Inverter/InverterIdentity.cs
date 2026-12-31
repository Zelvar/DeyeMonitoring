namespace DeyeMonitor.Core.Inverter;

public sealed record InverterIdentity(ushort DeviceType, string SerialNumber, int RatedPowerW);
