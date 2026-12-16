# Original Windows qualification · 15 December 2026

[Follow-up qualification](Continuation.md) covers the later code and the gaps listed here. This page retains the original measurements.

[Launcher](../LAUNCHER.md) · [build and mutations](final/automated.txt) · [check index](checks.md) · [evaluation](Evaluation.md) · [machine and earlier runs](Performance.md)

The tagged 2B tree (c793f59) was cloned recursively under the app's ignored scratch directory. The fresh build used the pinned WinPenKit project at e47b511. tools/run-checks.ps1 -Quick -Faults returned 0 with 23 core, 23 interaction and 33 app cases passing. The parallel test runner interleaved two summary lines. All 29 named mutations produced failures in their designated tests. The table below comes from individual Release executable invocations in the fresh clone, in the same order as the desktop portion of the script. The speed gates ran serially in the original checkout at the same app commit. No source changed between them. This was a split run. A single invocation of all switches from a fresh clone was not verified.

The first orchestration attempt passed split characters instead of the self-test switch. Stage 0 opened normally and was closed before input. The corrected run used string arrays. Window focus was provided for the named test apps. Injection used only the explicit --inject flag and paused other desktop tests. No physical pen was used. The injection results describe the Avalonia Pointer path only. Replay and API switching cannot certify real Wintab hover or contact.

|Stage|Self-test|Replay|Synthetic pen including self checks|Mapped points, arbitrary + calibrated|
|---|---:|---:|---:|---:|
|0|[14/14](final/0-selftest.txt)|[9/9](final/0-replay.txt)|[18/18](final/0-inject.txt)|[110 + 110](final/0.csv)|
|1|[25/25](final/1-selftest.txt)|[9/9](final/1-replay.txt)|[27/27](final/1-inject.txt)|[110 + 110](final/1.csv)|
|2A|[22/22](final/2A-selftest.txt)|[9/9](final/2A-replay.txt)|[18/18](final/2A-inject.txt)|[110 + 110](final/2A.csv)|
|2B|[22/22](final/2B-selftest.txt)|[9/9](final/2B-replay.txt)|[18/18](final/2B-inject.txt)|[110 + 110](final/2B.csv)|

## Release speed gates

[Clock log](final/timing.txt) · [All segments](speed.csv) · [Largest brushes by second and lift](final/largest.csv). All times below in ms except idle Hz. The over-25.42 column counts segments with at least one interval above 1.5 periods at the separate nominal 59 Hz monitor reading. The idle column is the first setup serialized by the supplied runner. Work is the largest segment p95. Lift is the maximum. Each gate repeats all seven workloads five times, including five sustained minutes per app. The clock includes setup, warm-up and work between timed strokes.

|Stage and JSON|Passed|Commits|Runner late|Idle Hz|Max gap|Over 25.42|Work|Lift|
|---|---:|---:|---:|---:|---:|---:|---:|---:|
|[0](../bench-results/0-20261215-133419-wgl.json)|35/35|90|0|33.09|36.82|40/40|0.62|0.58|
|[1](../bench-results/1-20261215-134234-wgl.json)|35/35|130|0|33.09|36.67|80/80|2.6|1.03|
|[2A](../bench-results/2A-20261215-135346-wgl.json)|35/35|100|0|33|36|50/50|1.63|0.83|
|[2B](../bench-results/2B-20261215-140244-wgl.json)|35/35|120|0|33.44|38.83|70/70|4.96|2.22|

The four speed gates took 38m 51s (495, 673, 537 and 626 seconds). All 140 supplied trials passed. All 440 judged stroke proofs advanced once. All 240 judged segments also exceeded the monitor-derived gap budget at least once. [Issue 1](https://github.com/TheSevenPens/codex-winpendemo-2/issues/1) remains open. This is evidence about callback intervals. It cannot establish which frames the monitor actually displayed.

## Disposition

The implemented automated suite passed. Full qualification remains incomplete. Stage 0 and 1 use the benchmark shell around the same canvas, outside the tester dock. See stage reports for missing proof, in particular all original mutations, AR5, native gestures and dialog coverage, individual PF8 variations, thumbnail and imported-layer comparisons and the mismatch between the wheel and K3/K4. The current 225% screen was exercised directly and the other scale factors arithmetically. No display settings were changed. The supplied runner and the shell were kept intact. Real pen pending in all four stages.
