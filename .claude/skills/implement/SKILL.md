---
name: implement
description: Implement one slice that is already specified and approved, without touching its specs.
---

Implement: $ARGUMENTS (default: the first slice in `AGENTS.md` marked `specified`)

1. Check that `git status` is clean and the specs of this slice are committed. If not, stop and say so.
2. Run `dotnet test --filter "Category=slice-0N"` and see it fail.
3. Write the least code in `src/` that makes it pass. Replace the throwing signatures; do not add options or layers no scenario needs.
4. Do not edit `tests/`. If a scenario seems wrong or impossible, stop and explain it to the user.
5. Run the filter again, then the specs of all slices marked `done`. All must pass.
6. Tidy up the code while the specs stay green.
7. Run `git diff --stat HEAD -- tests`. It must be empty.
8. Mark the slice `done` in `AGENTS.md`, commit as `feat: ...`, and report in two or three sentences.
