# Pen on Windows
[Brief](https://github.com/TheSevenPens/devnotes/issues/148) · [reading log](Reading.md) · [checks](tools/run-checks.ps1) · guide e5c4a3aac508e6b1b28c1b0ab35508a032489a0f

**Physical pen input needs rechecking.** The [live drawing report](reports/LiveDrawing.md) covers the mouse crash and missing pen strokes found after qualification. In 2A and 2B, check the input API in the status bar. Press F8 to switch between Wintab and Avalonia Pointer.

Stage tags mark the original milestones. The [speed results](reports/Continuation.md) below apply to 87b4f70, before the live drawing fixes.

Run `dotnet run -c Release --project src/Pen.App.Stage0`, substituting the stage suffix below. Append `-- --selftest` or `-- --replay [path]`.

|Stage and spec|Automated / tag|Qualification|Real pen|Limitations and checks|
|---|---|---|---|---|
|[0 Foundations](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-0-foundations.md)|Automated runner passed · stage-0-done · [cadence caveat](https://github.com/TheSevenPens/codex-winpendemo-2/issues/1)|[35/35 trials passed](reports/Continuation.md)|pending|[Bench only](reports/0.md), no undo or save|
|[1 Pen tester](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-1-pen-tester.md)|Implemented checks passed · stage-1-done|[35/35 trials passed](reports/Continuation.md)|pending|[Report](reports/1.md) · no saving or undo, rear end draws red|
|[2A Painter engine](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-2a-painter-engine.md)|Implemented checks passed · stage-2a-done|[35/35 trials passed](reports/Continuation.md)|pending|[Report](reports/2A.md) · no export or saving|
|[2B Painting app](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-2b-painting-app.md)|[Scope](reports/2B.md) · stage-2b-done|[35/35 trials passed](reports/Continuation.md)|pending|PNG only, no layered save, touch, selections, fills, transforms, groups or masks|


WinPenKit e47b511907a51f672b10287329cb7f646e026a65 · [current qualification](reports/Continuation.md) · [original run](reports/Qualification.md) · [evaluation](reports/Evaluation.md). No physical pen certification. PNG export in 2B flattens the picture. Closing loses the layers.

[Guide review](REVIEW.md) · [step times through qualification](reports/time.csv) · [review time and final total on issue 148](https://github.com/TheSevenPens/devnotes/issues/148)
