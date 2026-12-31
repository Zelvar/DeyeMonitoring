using System.Globalization;
using DeyeMonitor.Specs.Support;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

/// <summary>Sets up and inspects the fake inverter; shared by several features.</summary>
[Binding]
public sealed class InverterSteps(FakeInverter inverter)
{
    public const string AnySerialNumber = "2412345678";

    [Given("an inverter")]
    public void GivenAnInverter()
    {
    }

    [Given("an inverter with registers")]
    public void GivenAnInverterWithRegisters(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            inverter.Set(
                int.Parse(row["register"], CultureInfo.InvariantCulture),
                int.Parse(row["raw"], CultureInfo.InvariantCulture));
        }
    }

    [Given("an inverter of type {word} with serial number {string} and rated power {int} W")]
    public void GivenAnInverterOfType(string type, string serialNumber, int ratedPowerW)
        => inverter.SetIdentity(Convert.ToUInt16(type, 16), serialNumber, ratedPowerW);

    [Given("a supported inverter with battery at {int} percent")]
    public void GivenASupportedInverter(int percent)
    {
        inverter.SetIdentity(0x0601, AnySerialNumber, 30000);
        inverter.Set(588, percent);
    }

    [Given("the inverter sends its answers one byte at a time")]
    public void GivenByteByByte() => inverter.SendByteByByte = true;

    [Given("the inverter rejects requests with Modbus exception {int}")]
    public void GivenRejects(int code) => inverter.RejectWith = (byte)code;

    [Given("the inverter stops answering")]
    public void GivenStopsAnswering() => inverter.Silent = true;

    [Given("the inverter answers the next request too late")]
    public void GivenAnswersTooLate() => inverter.DelayNextAnswer = ModbusReadSteps.Timeout * 1.3;

    [Given("the inverter goes offline")]
    [When("the inverter goes offline")]
    public void GoesOffline() => inverter.Stop();

    [When("the inverter comes back with battery at {int} percent")]
    public void ComesBack(int percent)
    {
        inverter.Set(588, percent);
        inverter.Start();
    }

    [Given("grid power flips between {int} W and {int} W after every request")]
    public void GivenGridPowerFlips(int first, int second)
    {
        var current = first;
        inverter.SetPair(625, 690, current);
        inverter.AfterRequest = () =>
        {
            current = current == first ? second : first;
            inverter.SetPair(625, 690, current);
        };
    }

    [Then("the inverter has seen {int} connection")]
    public void ThenConnections(int expected) => Assert.Equal(expected, inverter.Connections);

    [Then("the inverter has only received read requests")]
    public void ThenOnlyReads()
    {
        Assert.NotEmpty(inverter.FunctionCodes);
        Assert.All(inverter.FunctionCodes, code => Assert.Equal(3, code));
    }
}
