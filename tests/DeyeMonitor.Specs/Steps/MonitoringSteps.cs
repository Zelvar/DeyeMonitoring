using DeyeMonitor.Core.Monitoring;
using DeyeMonitor.Core.Settings;
using DeyeMonitor.Specs.Support;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class MonitoringSteps(FakeInverter inverter) : IDisposable
{
    private InverterMonitor? _monitor;
    private int _pollSeconds = 10;
    private Task? _run;

    private InverterMonitor Monitor => _monitor ??= new InverterMonitor(new AppSettings
    {
        Host = "127.0.0.1",
        Port = inverter.Port,
        PollSeconds = _pollSeconds,
        TimeoutSeconds = 1,
    });

    [Given("the poll interval is {int} second")]
    public void GivenPollInterval(int seconds) => _pollSeconds = seconds;

    [Given("the monitor polls")]
    [When("the monitor polls")]
    public Task Poll() => Monitor.PollOnceAsync();

    [When("monitoring runs until {int} polls have completed")]
    public async Task WhenMonitoringRuns(int polls)
    {
        var completed = 0;
        var enough = new TaskCompletionSource();
        Monitor.Updated += (_, _) =>
        {
            if (Interlocked.Increment(ref completed) == polls)
            {
                enough.TrySetResult();
            }
        };

        using var stop = new CancellationTokenSource();
        _run = Monitor.RunAsync(stop.Token);
        await enough.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await stop.CancelAsync();
    }

    [Then("monitoring stops cleanly")]
    public Task ThenStopsCleanly() => _run!.WaitAsync(TimeSpan.FromSeconds(5));

    [Then("the monitor is {word}")]
    public void ThenStatus(string expected) => Assert.Equal(expected, Monitor.Status.ToString());

    [Then("the monitor shows battery at {int} percent")]
    public void ThenBattery(int percent)
    {
        Assert.Equal(percent, Monitor.LastSnapshot?.BatterySocPercent);
        Assert.NotNull(Monitor.LastReadAt);
    }

    [Then("the monitor has no reading")]
    public void ThenNoReading()
    {
        Assert.Null(Monitor.LastSnapshot);
        Assert.Null(Monitor.LastReadAt);
    }

    [Then("the monitor reports an error containing {string}")]
    public void ThenError(string text)
        => Assert.Contains(text, Monitor.LastError ?? "", StringComparison.OrdinalIgnoreCase);

    [Then("the monitor reports no error")]
    public void ThenNoError() => Assert.Null(Monitor.LastError);

    public void Dispose() => _monitor?.Dispose();
}
