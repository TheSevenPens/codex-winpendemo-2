# Pen
Windows x64, .NET 11 SDK. Run from the repository root.

```powershell
git submodule update --init
dotnet build Pen.slnx -c Release
pwsh -File tools/run-checks.ps1
```

See the [launcher](LAUNCHER.md). WinPenKit e47b511907a51f672b10287329cb7f646e026a65 is a project dependency. Pen.Desktop shares only native presentation and wiring across the executables. The shell and benchmark projects are copied intact under vendor so their relative resource paths resolve. Recordings under vendor include [Stroke Corpus by TheSevenPens](https://github.com/TheSevenPens/StrokeCorpus), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), unchanged. See [provenance](vendor/painting-app-ui/shell-spec/strokes/README.md).
