namespace DeyeMonitor.Core.Modbus;

/// <summary>Reading failed. The message is shown to the user as is.</summary>
public sealed class ModbusException(string message, Exception? innerException = null)
    : Exception(message, innerException);
