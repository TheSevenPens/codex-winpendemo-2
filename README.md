# Pen
Windows x64, .NET 11 SDK. Run from the repository root.

```powershell
git submodule update --init
dotnet build Pen.slnx -c Release
pwsh -File tools/run-checks.ps1
```

See the [launcher](LAUNCHER.md) and [current qualification](reports/Continuation.md). WinPenKit e47b511907a51f672b10287329cb7f646e026a65 is a project dependency. Pen.Desktop contains shared native presentation, input and stage-specific shell adapters. The shell and benchmark projects are copied intact under vendor so their relative resource paths resolve. Recordings under vendor include [Stroke Corpus by TheSevenPens](https://github.com/TheSevenPens/StrokeCorpus), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), unchanged. See [provenance](vendor/painting-app-ui/shell-spec/strokes/README.md).

Use -Profile to add the live render thread measurements to self-test. The default replay exercises all nine bundled recordings. Use --replay followed by a path for one file. Use -Quick for unit and headless tests, -Faults for mutation checks, -Bench for one supplied trial or -Gate for five. The default runs unit, headless, self-test and replay. Use -Inject explicitly on an unattended desktop. It prints a warning and checks foreground and position for every point. For manual launch, append -- --profile to measure render commands, or -- --bench --gate [--renderer=angle]. -Stages 0 limits the desktop portion to Stage 0. The apps need foreground access for screen checks, with exit 2 on obstruction. Set PEN_WAIT=1 for a 20-second foreground grace period.
