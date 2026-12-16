# Final local qualification after the review

**15 December 2026 · Release app [87b4f70](https://github.com/TheSevenPens/codex-winpendemo-2/commit/87b4f70) · automated run passed · real pen pending.**

[Launcher](../LAUNCHER.md) · [full transcript](continuation/complete.txt) · [check by ID](checks.md) · [evaluation](Evaluation.md) · [native files](NativeFiles.md) · [original review](../REVIEW.md)

The first review left gaps in fault coverage, brush and layer workflows, native dialogs, replay, allocation testing, and frame timing. This follow-up keeps the original milestones and the [first qualification](Qualification.md) intact. The stage tags still identify those milestones. Use main for the updated apps.

## Reproducing the run

From a fresh recursive clone under the app's ignored scratch directory on Seven's Windows 11 x64 PC, with .NET 11, Avalonia 12.1.2, WinPenKit e47b511 and the supplied shell and benchmark unchanged. The display was 3840 × 2160 at 225%, WGL on an RTX 3060 with driver 32.0.16.1088. No display or system settings changed. The script completed all 16 desktop invocations in one process with exit 0. Windows sometimes needed help foregrounding the named test window. The 20-second grace period allowed activation without changing any measured interval.

Only run the injection option on an unattended desktop. It announces itself before sending synthetic pen input. The app checks foreground, location and target ownership before every point and exits 2 on loss.

```powershell
git submodule update --init
$env:PEN_WAIT='1'
pwsh -NoProfile -File tools/run-checks.ps1 -Faults -Profile -Inject -Gate -Report scratch/complete.txt
```

The checks took **47m 24s** from 16:10:46 to 16:58:10 Pacific. Two obsolete API warnings in the supplied shell and conformance projects were left intact. No build errors. The [original build time](time.csv) stands separately. This continuation began around 14:17 and ran for roughly 2h 45m including documentation. About 38 minutes went to additional implementation, diagnostics and early checks, 47 minutes to the [first full run](continuation/pre-hover/complete.txt), 27 minutes to the hover change, a partial run and idle fix, 47 minutes to final qualification and the balance to supplemental measurements and reporting. Earlier coverage and timing claims describe their own commits.

## Checks and evidence

259 Release cases passed (39 core, 83 interaction, 137 app) with no skips. All 108 [faults](../tests/faults.csv) failed their designated tests. The Release suite includes separate negative cases for all 15 shell checks. Of 69 named faults in the three web lists, 67 apply. Both I14 prediction faults are inapplicable because this input path has no prediction API. Browser hosting, CSS, and DevTools checks give way to Windows equivalents. Later-stage layered save and autosave are outside this brief.

|Stage and manual checklist|Native with profile|Replay|Synthetic pen suite|Mapped points|
|---|---:|---:|---:|---:|
|[0](0.md)|[24/24](continuation/0-profile.json)|[25/25](continuation/0-replay.json)|[19/19](continuation/0-inject.json)|[220](continuation/0.csv)|
|[1](1.md)|[35/35](continuation/1-profile.json)|[25/25](continuation/1-replay.json)|[28/28](continuation/1-inject.json)|[220](continuation/1.csv)|
|[2A](2A.md)|[32/32](continuation/2A-profile.json)|[25/25](continuation/2A-replay.json)|[19/19](continuation/2A-inject.json)|[220](continuation/2A.csv)|
|[2B](2B.md)|[33/33](continuation/2B-profile.json)|[25/25](continuation/2B-replay.json)|[20/20](continuation/2B-inject.json)|[220](continuation/2B.csv)|

Each app replayed all nine packaged files at recorded timing, including the three multi-stroke tablet recordings, hardware CSV and two synthetic edge cases. Each file advanced the revision and matched direct core drawing. Fresh and partial screen rebuilds matched at three views. The [failed replay](continuation/replay-before.txt) exposed a CSV tip bit interpreted as a barrel button and a release with nonzero pressure. The converter and replay now handle both. The display arithmetic covers seven scales. Actual screen pixels were checked at 225% only.

Injection measured 110 arbitrary targets and 110 calibrated targets per stage. Maximum delivery-to-document mapping error was zero at printed precision. The injected aim differs from delivered positions by up to 0.135904 document pixels on the unrestricted path and under 0.01 after calibration. The pen drag dismissing brush settings left no paint or undo. Injection tests Avalonia Pointer. Recorded input and switching Wintab sessions cannot certify a physical driver.

Additional coverage includes mid-undo failure and rollback, opacity on a rotated mirrored view, complete intermediate history and visible thumbnail comparisons, brush independence, hover outlines, all menu centers, focus after sliders and Escape, shortcut clashes, favorite gestures, short hex and wheel orientation, promoted settings and preference reload. Windows import and both exports were exercised on disposable images with 24 million pixels checked. Cancel kept the imported document after export. Headless tests also exercised Discard and duplicate close requests.

## Frame timing

The original run exceeded the monitor budget in 240 of 240 measured segments. With a foreground owner and a brief post-lift redraw, that fell to [20 of 240](continuation/pre-hover/gates.csv), all sustained. Keeping callbacks active through gaps between hover readings fixed that pattern in a [one-minute probe](continuation/hover-probe.txt). A 350 ms grace period on hover also caused an [idle failure](continuation/idle-before.txt) in Stage 1. Those two completed gates are retained, including a 43.2 ms gap on one Opacity segment. The final app gives hover 40 ms and lift 350 ms. [Stage 1 then passed](continuation/idle-after.txt). All four apps requested zero callbacks during 1,100 ms idle after a 100 ms settle.

The runner measures idle refresh in each window but writes just the first. For a second check, the primary Windows display mode reported 60 Hz, giving a 25 ms threshold at 1.5 periods. The video controller's earlier 59 Hz figure gives 25.42 ms. Every judged segment passed both comparisons. These are callback intervals. They do not establish panel scanout or physical pen latency.

|Final JSON|Trials|Commits|First idle Hz|Segments over 25 ms|Max gap ms|Worst work p95 ms|Max lift ms|
|---|---:|---:|---:|---:|---:|---:|---:|
|[0](../bench-results/0-20261215-161418-wgl.json)|35/35|90|41.73|0/40|21.56|0.70|0.70|
|[1](../bench-results/1-20261215-162412-wgl.json)|35/35|130|47.98|0/80|22.45|2.56|1.30|
|[2A](../bench-results/2A-20261215-163703-wgl.json)|35/35|100|32.95|0/50|22.47|1.10|1.02|
|[2B](../bench-results/2B-20261215-164748-wgl.json)|35/35|120|32.61|0/70|21.53|4.33|10.85|

Five consecutive trials per workload, including five sustained minutes per stage. Every judged stroke advanced the revision by one. No foreground loss, tracing or runner late frames. See [all sessions and failures](speed.csv), [gates](continuation/gates.csv), [seconds and lifts](continuation/seconds.csv) and [late intervals](continuation/late.csv). The full JSONs include warm-ups. A [deliberate focus loss](continuation/focus.txt) was correctly rejected with [zero revision gain](../bench-results/2B-20261215-145121-wgl.json).

Run each Stage 1, 2A or 2B executable with `--bench --extras` from the root for supplemental measurements. These use the supplied runner with separate workload definitions generated under scratch, keeping the standard gate and thresholds unchanged. [Stage 1](continuation/final-extra1.txt), [2A](continuation/final-extra2A.txt) and [2B](continuation/final-extra2B.txt) passed 14/14 cases with 42 commits and a 19.37 ms maximum. All brushes ran at Fit and 200%. In 2B the fast stroke with and without thumbnails had worst work p95 of 3.28 and 1.20 ms at Fit, 0.43 and 0.42 ms at 200%. The imported 4000 × 3000 gradient, upright and 65° Pencil, 500 px end taper and stationary spray cases also passed. Single-trial differences are observations, not stable estimates of cost.

## Limits and further checks

* The separate 2B stationary spray profile produced 118 callbacks in two seconds, alpha 6 to 199, p95 16.87 ms, maximum 31.56 ms and zero idle callbacks. That maximum exceeds one and a half periods even though the profile and supplied workload passed. Renderer command medians were below 1 ms at both zooms with a 128 MiB cache. Individual submissions peaked at 5.372 ms in 2B Fit contact. [Issue 1](https://github.com/TheSevenPens/codex-winpendemo-2/issues/1) remains open for callback timing. The passing gates cannot rule out occasional stalls.
* Testing every tip exposed [1.49–1.80 MB allocations](continuation/allocation-before.txt) in Stage 1. Reusing precise alpha blocks reduced this to [zero measured managed bytes](continuation/allocation-after.txt) on warmed replay for all ten tips. This measures core rasterization and bitmap uploads, excluding retained undo data, the windowing system and GPU memory.
* Only Seven can verify the real tablet's pressure range, tilt, barrel buttons, eraser end, first stroke after switching apps, hardware hover and exit, drawing across docks, long press, Windows pen feedback, perceived latency and brush feel. Use the four linked stage checklists above. Stage 2B exports flat PNG files. Closing loses editable layers even after export.
