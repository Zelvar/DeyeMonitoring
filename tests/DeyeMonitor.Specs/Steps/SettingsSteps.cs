using DeyeMonitor.Core.Settings;
using Reqnroll;
using Xunit;

namespace DeyeMonitor.Specs.Steps;

[Binding]
public sealed class SettingsSteps : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "DeyeMonitor.Specs", Guid.NewGuid().ToString("N"));
    private AppSettings _settings = new();
    private IReadOnlyList<string> _invalid = [];
    private string _damagedContent = "";

    // The folder does not exist yet, exactly as on a first start.
    private string FilePath => Path.Combine(_folder, "settings.json");

    [Given("no settings file")]
    public void GivenNoFile() => Assert.False(File.Exists(FilePath));

    [Given("a settings file containing {string}")]
    public void GivenFile(string content)
    {
        _damagedContent = content;
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, content);
    }

    [Given("valid settings")]
    public void GivenValidSettings() => _settings = new AppSettings { Host = "192.168.1.50" };

    [Given("{word} is set to {string}")]
    public void GivenSetting(string name, string value) => _settings = name switch
    {
        "Host" => _settings with { Host = value },
        "Port" => _settings with { Port = int.Parse(value) },
        "UnitId" => _settings with { UnitId = int.Parse(value) },
        "PollSeconds" => _settings with { PollSeconds = int.Parse(value) },
        "TimeoutSeconds" => _settings with { TimeoutSeconds = int.Parse(value) },
        "EnergyScale" => _settings with { EnergyScale = int.Parse(value) },
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown setting"),
    };

    [When("I load the settings")]
    public void WhenILoad() => _settings = new SettingsStore(FilePath).Load();

    [When("I save host {string} with port {int} and energy scale {decimal}")]
    public void WhenISave(string host, int port, decimal scale)
        => new SettingsStore(FilePath).Save(new AppSettings { Host = host, Port = port, EnergyScale = scale });

    [When("I validate the settings")]
    public void WhenIValidate() => _invalid = _settings.Validate();

    [Then("the host is {string}")]
    public void ThenHost(string expected) => Assert.Equal(expected, _settings.Host);

    [Then("the port is {int}")]
    public void ThenPort(int expected) => Assert.Equal(expected, _settings.Port);

    [Then("the loaded energy scale is {decimal}")]
    public void ThenEnergyScale(decimal expected) => Assert.Equal(expected, _settings.EnergyScale);

    [Then("the damaged file is kept as a backup")]
    public void ThenBackup() => Assert.Equal(_damagedContent, File.ReadAllText(FilePath + ".bak"));

    [Then("there are no invalid settings")]
    public void ThenNoneInvalid() => Assert.Empty(_invalid);

    [Then("the only invalid setting is {word}")]
    public void ThenOnlyInvalid(string name) => Assert.Equal(name, Assert.Single(_invalid));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }
}
