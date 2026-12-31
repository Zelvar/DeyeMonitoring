using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Monitoring;
using DeyeMonitor.Core.Simulation;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class SimulationSteps : IDisposable
{
    private SimulatedInverter? _simulation;
    private InverterMonitor? _monitor;
    private List<InverterSnapshot> _day = [];

    [Given("the simulated inverter is running")]
    public void GivenRunning() => _simulation = new SimulatedInverter();

    [When("the app reads the simulated inverter")]
    public Task WhenRead()
    {
        _monitor = new InverterMonitor(_simulation!.Settings);
        return _monitor.PollOnceAsync();
    }

    [When("a whole simulated day passes")]
    public void WhenDayPasses()
        => _day = [.. Enumerable.Range(0, 240).Select(i => SimulatedInverter.At(SimulatedInverter.DayLength * (i / 240.0)))];

    [Then("the app is connected to an inverter rated {int} W")]
    public void ThenConnected(int ratedPowerW)
    {
        Assert.Null(_monitor!.LastError);
        Assert.Equal(ConnectionStatus.Connected, _monitor.Status);
        Assert.Equal(ratedPowerW, _monitor.Identity?.RatedPowerW);
    }

    [Then("the app has a reading")]
    public void ThenReading() => Assert.NotNull(_monitor!.LastSnapshot);

    [Then("solar power is {int} W at night and more than {int} W at its peak")]
    public void ThenSolar(int night, int peak)
    {
        Assert.Equal(night, _day[0].SolarPowerW);
        Assert.True(_day.Max(s => s.SolarPowerW) > peak);
    }

    [Then("the battery both charges and discharges")]
    public void ThenBattery()
    {
        Assert.Contains(_day, s => s.BatteryPowerW < -1000);
        Assert.Contains(_day, s => s.BatteryPowerW > 1000);
    }

    [Then("the grid both imports and exports")]
    public void ThenGrid()
    {
        Assert.Contains(_day, s => s.GridPowerW > 1000);
        Assert.Contains(_day, s => s.GridPowerW < -1000);
    }

    [Then("the battery level stays between {int} and {int} percent")]
    public void ThenBatteryLevel(int low, int high)
        => Assert.All(_day, s => Assert.InRange(s.BatterySocPercent, low, high));

    [Then("solar, battery and grid power together always equal the load")]
    public void ThenBalanced()
        => Assert.All(_day, s => Assert.Equal(s.LoadPowerW, s.SolarPowerW + s.BatteryPowerW + s.GridPowerW));

    public void Dispose()
    {
        _monitor?.Dispose();
        _simulation?.Dispose();
    }
}
