using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Settings;

namespace DeyeMonitor.Core.Simulation;

/// <summary>Modbus TCP server on this computer that plays a day of an inverter, for trying the app without one.</summary>
public sealed class SimulatedInverter : IDisposable
{
    public static readonly TimeSpan DayLength = TimeSpan.FromMinutes(2);

    /// <summary>Starts listening on a free local port.</summary>
    public SimulatedInverter() => throw new NotImplementedException("slice-08");

    /// <summary>Settings that connect the app to this simulation.</summary>
    public AppSettings Settings => throw new NotImplementedException("slice-08");

    /// <summary>What the inverter shows at a moment of the simulated day, which starts at midnight.</summary>
    public static InverterSnapshot At(TimeSpan elapsed) => throw new NotImplementedException("slice-08");

    public void Dispose()
    {
    }
}
