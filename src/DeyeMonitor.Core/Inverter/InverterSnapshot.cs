namespace DeyeMonitor.Core.Inverter;

public enum RunState
{
    Standby = 0,
    SelfTest = 1,
    Normal = 2,
    Alarm = 3,
    Fault = 4,
}

/// <summary>One reading of the inverter.</summary>
public sealed record InverterSnapshot
{
    public RunState RunState { get; init; }

    public int Pv1PowerW { get; init; }
    public int Pv2PowerW { get; init; }
    public int Pv3PowerW { get; init; }
    public int SolarPowerW { get; init; }

    /// <summary>Positive = discharging, negative = charging.</summary>
    public int BatteryPowerW { get; init; }
    public int BatterySocPercent { get; init; }
    public decimal BatteryVoltageV { get; init; }
    public decimal BatteryTemperatureC { get; init; }

    /// <summary>Positive = importing, negative = exporting.</summary>
    public int GridPowerW { get; init; }
    public decimal GridFrequencyHz { get; init; }

    public int LoadPowerW { get; init; }

    public decimal SolarTodayKwh { get; init; }
    public decimal LoadTodayKwh { get; init; }
    public decimal GridImportTodayKwh { get; init; }
    public decimal GridExportTodayKwh { get; init; }
    public decimal BatteryChargeTodayKwh { get; init; }
    public decimal BatteryDischargeTodayKwh { get; init; }
}
