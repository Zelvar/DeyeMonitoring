# Architecture

    Desktop (Avalonia)  ->  Core
    Specs          ->  Core  ->  Modbus TCP  ->  FakeInverter (in the test process)

Core, from the outside in:

| Folder | Job |
|---|---|
| Dashboard | Turns a reading into the texts the window shows |
| Monitoring | Polls, keeps the last good reading, recovers after errors |
| Settings | One JSON file |
| Inverter | Registers to real units; the only place that knows Deye |
| Modbus | Bytes over TCP, function 3 only |

Specs drive the real code over a real local socket. The only fake is the inverter.

## Decisions

- **Avalonia on .NET 10.** One codebase for Windows and Linux, XAML close to WPF, fits in one file. Costs two NuGet packages; WPF runs on Windows only.
- **Own Modbus client.** One function is needed, about 100 lines. A library would add packages to the exe and bring write functions along.
- **One connection, one request at a time.** Loggers and gateways handle few clients. After any failure the connection is dropped and reopened.
- **Errors become state.** The monitor never throws at the window.
- **Settings in `%LOCALAPPDATA%\DeyeMonitor\settings.json`, on Linux `~/.local/share/DeyeMonitor/settings.json`.** The exe can then live in any folder, including read-only ones.

## Slice 06: the window

No BDD here, because XAML automation costs more than it finds. Everything that decides something is already specified in slices 03 to 05. The window:

- shows the five texts of `DashboardView`, greyed when `IsStale`, plus the time of the last reading
- opens the settings dialog when `Validate()` reports anything, for example on first start
- runs `RunAsync` in the background, moves `Updated` to the UI thread, cancels on close

Check by hand: first start, live values against the inverter display, network cable out and in, close while polling, published file on a PC without .NET. On both Windows and Linux.

## How to extend

| Wish | Where |
|---|---|
| Another value on screen | Scenario in 02 (and 05 if shown), property in `InverterSnapshot` |
| Solarman V5 logger (port 8899) | Extract an interface from `ModbusTcpClient`, add the second client |
| History | Append daily CSV files from `Updated`; consider SQLite only when you need queries |
| Changing inverter settings | Separate decision: whitelist, confirmation, read-back. Not before reading works on the real device |

## Left out on purpose

Dependency injection container, MVVM framework, logging framework, plug-ins, mediator, repository layer. Add one when a spec needs it.
