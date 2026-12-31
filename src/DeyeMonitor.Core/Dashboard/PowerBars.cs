using DeyeMonitor.Core.Inverter;

namespace DeyeMonitor.Core.Dashboard;

/// <summary>How full each bar is, 0 to 100 percent of the rated power, and the label at the end of the scale.</summary>
public sealed record PowerBars(double Solar, double Battery, double Grid, double Load, string Max)
{
    public static PowerBars From(InverterSnapshot? snapshot, int? ratedPowerW)
        => throw new NotImplementedException("slice-07");
}
