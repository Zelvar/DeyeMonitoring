# Deye Monitor

Live view of a Deye SUN-30K-SG02HP3-EU-AM3 inverter over Modbus TCP. Windows and Linux, one file, no server, no database.

**State:** slices 01-06 are implemented and `dotnet test` passes. Not yet checked against a real inverter
or on Windows; see the manual checks in [docs/architecture.md](docs/architecture.md).

## Start

You need Windows or Linux, the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Git.

    dotnet build
    dotnet test
    dotnet run --project src/DeyeMonitor.Desktop

## Check the inverter before trusting the values

    dotnet run tools/probe.cs -- 192.168.1.50

It only reads. Compare the output with the inverter display and tick off the open questions in
[docs/deye-modbus.md](docs/deye-modbus.md).

## Develop with AI

Open the folder in Claude Code:

    /implement slice-07        make the next approved specs pass
    /spec show grid voltages   describe something new first, as failing scenarios

Claude Code asks you before editing anything under `tests/`. Decline while implementing.
Other tools read the same rules from [AGENTS.md](AGENTS.md).

## Build the app

    dotnet publish src/DeyeMonitor.Desktop -r win-x64 -o dist      # dist/DeyeMonitor.exe
    dotnet publish src/DeyeMonitor.Desktop -r linux-x64 -o dist    # dist/DeyeMonitor

Either can be built on either system. The result runs on x64 without .NET installed.
