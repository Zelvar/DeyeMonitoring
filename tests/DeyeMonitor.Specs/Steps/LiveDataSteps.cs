using System.Globalization;
using DeyeMonitor.Core.Inverter;
using DeyeMonitor.Core.Modbus;
using DeyeMonitor.Specs.Support;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class LiveDataSteps(FakeInverter inverter) : IDisposable
{
    private readonly ModbusTcpClient _client = new("127.0.0.1", inverter.Port, 1, ModbusReadSteps.Timeout);
    private readonly List<InverterSnapshot> _snapshots = [];
    private decimal _energyScale = 1m;
    private InverterIdentity? _identity;
    private UnsupportedInverterException? _refusal;

    [Given("the energy scale is {decimal}")]
    public void GivenEnergyScale(decimal scale) => _energyScale = scale;

    [When("I identify the inverter")]
    public async Task WhenIIdentify()
    {
        try
        {
            _identity = await new DeyeInverter(_client, _energyScale).IdentifyAsync();
        }
        catch (UnsupportedInverterException e)
        {
            _refusal = e;
        }
    }

    [When("I read the live data")]
    public Task WhenIReadTheLiveData() => WhenIReadTheLiveDataTimes(1);

    [When("I read the live data {int} times")]
    public async Task WhenIReadTheLiveDataTimes(int times)
    {
        var deye = new DeyeInverter(_client, _energyScale);
        for (var i = 0; i < times; i++)
        {
            _snapshots.Add(await deye.ReadSnapshotAsync());
        }
    }

    [Then("its serial number is {string}")]
    public void ThenSerialNumber(string expected) => Assert.Equal(expected, _identity!.SerialNumber);

    [Then("its rated power is {int} W")]
    public void ThenRatedPower(int expected) => Assert.Equal(expected, _identity!.RatedPowerW);

    [Then("it is refused as unsupported")]
    public void ThenRefused()
    {
        Assert.Null(_identity);
        Assert.NotNull(_refusal);
    }

    /// <summary>The step names a property of InverterSnapshot, e.g. "Pv1PowerW is 8120".</summary>
    [Then("{word} is {decimal}")]
    public void ThenReadingIs(string reading, decimal expected)
    {
        var property = typeof(InverterSnapshot).GetProperty(reading);
        Assert.NotNull(property);
        var actual = Convert.ToDecimal(property.GetValue(_snapshots[^1]), CultureInfo.InvariantCulture);
        Assert.Equal(expected, actual);
    }

    [Then("the run state is {word}")]
    public void ThenRunState(string expected) => Assert.Equal(expected, _snapshots[^1].RunState.ToString());

    [Then("every grid power reading is {int} W or {int} W")]
    public void ThenEveryGridPower(int first, int second)
        => Assert.All(_snapshots, snapshot => Assert.Contains(snapshot.GridPowerW, new[] { first, second }));

    public void Dispose() => _client.Dispose();
}
