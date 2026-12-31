# Deye Monitor

Live view of a Deye SUN-30K-SG02HP3-EU-AM3 inverter over Modbus TCP. Windows, one exe, no server, no database.

**State: presetup.** Specs, contracts and an empty window exist. No feature is implemented yet, so
`dotnet test` fails on purpose.

## Start

You need Windows, the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Git.

    git init
    git add .
    git commit -m "spec: presetup"
    dotnet build
    dotnet test --filter "Category=slice-01"

Expected: the build succeeds, the slice 01 scenarios fail with `NotImplementedException`.

## Check the inverter before writing code

    dotnet run tools/probe.cs -- 192.168.1.50

It only reads. Compare the output with the inverter display and tick off the open questions in
[docs/deye-modbus.md](docs/deye-modbus.md).

## Develop with AI

Open the folder in Claude Code:

    /implement slice-01        make the next approved specs pass
    /spec show grid voltages   describe something new first, as failing scenarios

Claude Code asks you before editing anything under `tests/`. Decline while implementing.
Other tools read the same rules from [AGENTS.md](AGENTS.md).

## Build the exe

    dotnet publish src/DeyeMonitor.Desktop -o dist

`dist/DeyeMonitor.exe` runs on Windows x64 without .NET installed.
