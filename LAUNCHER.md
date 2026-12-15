# Pen on Windows
[Brief](https://github.com/TheSevenPens/devnotes/issues/148) · [reading log](Reading.md) · [checks](tools/run-checks.ps1) · guide e5c4a3aac508e6b1b28c1b0ab35508a032489a0f

Run `dotnet run -c Release --project src/Pen.App.Stage0`, substituting the stage suffix below. Append `-- --selftest` or `-- --replay [path]`.

|Stage and spec|Automated / tag|Qualification|Real pen|Limitations and checks|
|---|---|---|---|---|
|[0 Foundations](https://github.com/TheSevenPens/devnotes/blob/e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/build-a-pen-web-app/specs/stage-0-foundations.md)|Automated runner passed · stage-0-done · [cadence caveat](https://github.com/TheSevenPens/codex-winpendemo-2/issues/1)|pending|pending|[Bench only](reports/0.md), no undo or save|

