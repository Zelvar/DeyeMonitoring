namespace DeyeMonitor.Core.Inverter;

/// <summary>Other Deye families use other registers and scales, so their values would be wrong.</summary>
public sealed class UnsupportedInverterException(string message) : Exception(message);
