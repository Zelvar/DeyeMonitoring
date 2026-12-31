---
name: spec
description: Specify new behaviour or a bug as a failing BDD scenario, before any implementation. Use for every new feature, change or bug fix.
---

Specify: $ARGUMENTS

1. Read the existing features in `tests/DeyeMonitor.Specs/Features`. Extend one if it fits; otherwise add `0N-name.feature` tagged `@slice-0N`.
2. If the wish is ambiguous, ask the user now, not after writing.
3. Write scenarios in the user's language: what they see, not classes or methods. Cover the normal case and the failures that can really happen. Keep it small.
4. Reuse existing steps. Add missing ones in `Steps/`; use `FakeInverter` for anything on the network, with registers from `docs/deye-modbus.md`.
5. In `src/`, add only the signatures the steps need, each throwing `NotImplementedException("slice-0N")`. No logic.
6. Run `dotnet test --filter "Category=slice-0N"`. New scenarios must fail because behaviour is missing, not because of a compile error or a missing step.
7. Add the slice to the table in `AGENTS.md` as `specified`.
8. Show the user the scenarios and stop. Do not implement. After approval, commit as `spec: ...`.
