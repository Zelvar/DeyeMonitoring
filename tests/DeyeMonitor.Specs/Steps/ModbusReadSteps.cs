using DeyeMonitor.Core.Modbus;
using DeyeMonitor.Specs.Support;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class ModbusReadSteps(FakeInverter inverter) : IDisposable
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    private ModbusTcpClient? _client;
    private ushort[]? _values;
    private ModbusException? _error;

    [When("I read {int} registers from {int}")]
    public async Task WhenIRead(int count, int start)
    {
        _client ??= new ModbusTcpClient("127.0.0.1", inverter.Port, 1, Timeout);
        _values = null;
        _error = null;
        try
        {
            _values = await _client.ReadHoldingRegistersAsync((ushort)start, (ushort)count);
        }
        catch (ModbusException e)
        {
            _error = e;
        }
    }

    [Then("I get the raw values {string}")]
    public void ThenValues(string expected)
    {
        Assert.Null(_error);
        Assert.Equal(expected, string.Join(", ", _values!));
    }

    [Then("the read fails with {string}")]
    public void ThenFails(string message)
    {
        Assert.NotNull(_error);
        Assert.Contains(message, _error.Message, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose() => _client?.Dispose();
}
