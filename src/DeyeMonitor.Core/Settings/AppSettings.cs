namespace DeyeMonitor.Core.Settings;

public sealed record AppSettings
{
    /// <summary>IP address or host name of the Modbus TCP endpoint (logger or RS485 gateway).</summary>
    public string Host { get; init; } = "";
    public int Port { get; init; } = 502;
    public int UnitId { get; init; } = 1;
    public int PollSeconds { get; init; } = 10;
    public int TimeoutSeconds { get; init; } = 3;

    /// <summary>kWh per count of the energy counters: 1 on newer firmware, 0.1 on older.</summary>
    public decimal EnergyScale { get; init; } = 1m;

    /// <summary>Returns the names of invalid settings; empty when all are valid.</summary>
    public IReadOnlyList<string> Validate()
    {
        var invalid = new List<string>();
        Require(!string.IsNullOrWhiteSpace(Host), nameof(Host));
        Require(Port is >= 1 and <= 65535, nameof(Port));
        Require(UnitId is >= 1 and <= 247, nameof(UnitId));
        Require(PollSeconds >= 1, nameof(PollSeconds));
        Require(TimeoutSeconds >= 1, nameof(TimeoutSeconds));
        Require(EnergyScale > 0, nameof(EnergyScale));
        return invalid;

        void Require(bool valid, string name)
        {
            if (!valid)
            {
                invalid.Add(name);
            }
        }
    }
}
