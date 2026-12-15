# Pen on Windows
[Brief](https://github.com/TheSevenPens/devnotes/issues/148) · [reading log](Reading.md) · [checks](tools/run-checks.ps1) · guide e5c4a3aac508e6b1b28c1b0ab35508a032489a0f

Run `dotnet run -c Release --project src/Pen.App.Stage0`, substituting the stage suffix below. Append `-- --selftest` or `-- --replay [path]`.

|Stage and spec|Automated / tag|Qualification|Real pen|Limitations and checks|
|---|---|---|---|---|
|[0 Foundations](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-0-foundations.md)|Automated runner passed · stage-0-done · [cadence caveat](https://github.com/TheSevenPens/codex-winpendemo-2/issues/1)|pending|pending|[Bench only](reports/0.md), no undo or save|
|[1 Pen tester](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-1-pen-tester.md)|Implemented checks passed · stage-1-done|pending|pending|[Report](reports/1.md) · no saving or undo, rear end draws red|
|[2A Painter engine](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-2a-painter-engine.md)|Implemented checks passed · stage-2a-done|pending|pending|[Report](reports/2A.md) · no export or saving|
|[2B Painting app](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-2b-painting-app.md)|[Scope](reports/2B.md) · stage-2b-done|pending|pending|PNG only, no layered save, touch, selections, fills, transforms, groups or masks|
