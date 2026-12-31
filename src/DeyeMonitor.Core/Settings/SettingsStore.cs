namespace DeyeMonitor.Core.Settings;

/// <summary>Keeps settings in one JSON file.</summary>
public sealed class SettingsStore
{
    public SettingsStore(string filePath)
    {
    }

    public AppSettings Load() => throw new NotImplementedException("slice-04");

    public void Save(AppSettings settings) => throw new NotImplementedException("slice-04");
}
