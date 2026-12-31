# Deye Monitor

Small desktop app for Windows and Linux that shows live data from a Deye SUN-30K-SG02HP3-EU-AM3
inverter over Modbus TCP. One exe, runs locally, no server, no database.

## The rule: spec first

Behaviour is described in `tests/DeyeMonitor.Specs/Features` BEFORE it is implemented.

1. **Spec** (`/spec`): write the scenario, its steps and the throwing signatures it needs.
   See it fail. The user approves. Commit.
2. **Implement** (`/implement`): write the least code in `src/` that makes it pass. Commit.

- Never write or change a scenario to match code that already exists.
- While implementing, `tests/` is read-only. If a spec looks wrong, stop and ask the user.
- A bug fix starts with a failing scenario too.
- No extra unit tests for what a scenario already covers.

## Commands

    dotnet build
    dotnet test                                      # everything
    dotnet test --filter "Category=slice-01"         # one slice
    dotnet run --project src/DeyeMonitor.Desktop
    dotnet publish src/DeyeMonitor.Desktop -r win-x64 -o dist    # dist/DeyeMonitor.exe
    dotnet publish src/DeyeMonitor.Desktop -r linux-x64 -o dist  # dist/DeyeMonitor
    dotnet run tools/probe.cs -- <ip> [port] [unit]  # read a real inverter

## Slices, in order

| Slice | Feature | State |
|---|---|---|
| 01 | Read registers over Modbus TCP | done |
| 02 | Inverter values in real units | done |
| 03 | Monitoring that survives a bad network | done |
| 04 | Settings file | done |
| 05 | Dashboard texts | done |
| 06 | Window: bind DashboardView, settings dialog, start and stop monitoring | implemented; manual check open, see docs/architecture.md |
| 07 | Power bars from 0 to rated power | specified |
| 08 | Simulated inverter, `--simulate` | specified |

States: specified -> done. Update the state in the implementing commit.
Specs of later slices fail with `NotImplementedException("slice-0N")`; that is expected.
Specs of slices marked done must always pass.

## Boundaries

- `Core` has no UI and no NuGet packages. `Desktop` only binds and wires; any decision goes to Core behind a spec.
- Read only: Modbus function 3 is the only function allowed. Never add a write function unless the user asks for it explicitly; a wrong write can shut the inverter down.
- Never guess a register, scale or sign. Use `docs/deye-modbus.md`; if it is not there, ask.
- Never read the two halves of a 32-bit value in separate requests.
- New NuGet package, project or interface with a single implementation: ask first.

## Read when needed

- `docs/architecture.md`: structure, decisions, what is deliberately left out
- `docs/deye-modbus.md`: registers, scales, signs, connection, open questions
