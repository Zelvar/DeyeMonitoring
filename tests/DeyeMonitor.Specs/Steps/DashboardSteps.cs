using DeyeMonitor.Core.Dashboard;
using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Monitoring;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class DashboardSteps
{
    private InverterSnapshot? _snapshot;
    private DashboardView? _view;
    private PowerBars? _bars;

    [Given("no reading")]
    public void GivenNoReading() => _snapshot = null;

    [Given("a reading with battery power {int} W at {int} percent")]
    public void GivenBattery(int power, int percent)
        => _snapshot = new InverterSnapshot { BatteryPowerW = power, BatterySocPercent = percent };

    [Given("a reading with grid power {int} W")]
    public void GivenGrid(int power) => _snapshot = new InverterSnapshot { GridPowerW = power };

    [Given("a reading with solar power {int} W and load power {int} W")]
    public void GivenSolarAndLoad(int solar, int load)
        => _snapshot = new InverterSnapshot { SolarPowerW = solar, LoadPowerW = load };

    [When("the dashboard is shown as {word}")]
    public void WhenShown(string status) => Show(status, null);

    [When("the dashboard is shown as {word} with error {string}")]
    public void WhenShownWithError(string status, string error) => Show(status, error);

    [Then("the solar text is {string}")]
    public void ThenSolar(string expected) => Assert.Equal(expected, _view!.Solar);

    [Then("the battery text is {string}")]
    public void ThenBattery(string expected) => Assert.Equal(expected, _view!.Battery);

    [Then("the grid text is {string}")]
    public void ThenGrid(string expected) => Assert.Equal(expected, _view!.Grid);

    [Then("the load text is {string}")]
    public void ThenLoad(string expected) => Assert.Equal(expected, _view!.Load);

    [Then("the status text is {string}")]
    public void ThenStatus(string expected) => Assert.Equal(expected, _view!.Status);

    [Then("the values are marked as stale")]
    public void ThenStale() => Assert.True(_view!.IsStale);

    [Then("the values are not marked as stale")]
    public void ThenNotStale() => Assert.False(_view!.IsStale);

    [When("the bars are shown for an inverter rated {int} W")]
    public void WhenBarsShown(int ratedPowerW) => _bars = PowerBars.From(_snapshot, ratedPowerW);

    [When("the bars are shown for an unknown inverter")]
    public void WhenBarsShownForUnknown() => _bars = PowerBars.From(_snapshot, null);

    [Then("the solar bar is {int} percent full")]
    public void ThenSolarBar(int expected) => Assert.Equal(expected, _bars!.Solar, 1);

    [Then("the battery bar is {int} percent full")]
    public void ThenBatteryBar(int expected) => Assert.Equal(expected, _bars!.Battery, 1);

    [Then("the grid bar is {int} percent full")]
    public void ThenGridBar(int expected) => Assert.Equal(expected, _bars!.Grid, 1);

    [Then("the load bar is {int} percent full")]
    public void ThenLoadBar(int expected) => Assert.Equal(expected, _bars!.Load, 1);

    [Then("the bars end at {string}")]
    public void ThenBarsEnd(string expected) => Assert.Equal(expected, _bars!.Max);

    private void Show(string status, string? error)
        => _view = DashboardView.From(Enum.Parse<ConnectionStatus>(status), _snapshot, error);
}
