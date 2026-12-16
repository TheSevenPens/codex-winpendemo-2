# Performance

[New foreground measurements and supplemental workloads](Continuation.md). The following tables describe the first run.

[All judged segments](speed.csv) · [Raw benchmark reports](../bench-results)

Windows 11 build 26200 x64, NVIDIA GeForce RTX 3060, driver 32.0.16.1088, 3840 × 2160 display at 225%, Windows video controller reports 59 Hz. Release .NET 11, Avalonia 12.1.2. Fixed replay uses Avalonia Pointer through WinPenKit. The raw result's graphics backend is authoritative for the selected path.

|Stage / run|Trials per workload|Runner late|Max gap ms|Worst segment work p95 ms|Max lift ms|Verified commits|
|---|---:|---:|---:|---:|---:|---:|
|[0 WGL baseline](../bench-results/0-20261215-121934-wgl.json)|5|0|36.22|7.52|7.72|90|
|[0 ANGLE low latency](../bench-results/0-20261215-122749-angle.json)|5|0|36.69|7.92|7.30|90|

The [cached WGL gate](../bench-results/0-20261215-123940-wgl.json) passed 35/35 with zero runner late intervals, a 36.16 ms maximum gap, 0.80 ms worst work p95, 0.32 ms worst lift and 90 commits. All 40 segments exceeded the monitor threshold at least once.

The CSV includes short diagnostic runs as well. Regenerate with `pwsh -File tools/speed-log.ps1`. Each segment links back by file, workload and trial number to the heap readings, stroke proofs, per-second work means and individual late intervals. Warmups stay in JSON only. The benchmark measures the median period of 90 idle callbacks for each new window, but persists only the first. That median can exceed 30 ms. Compare the independent DisplayGap column, which flags **any** segment with a maximum over 1500/59 ms for the original run or 1500 / primaryHz in newer files. A segment count is a lower bound on misses, not a count of late frames. The supplied JSON does not retain all interval samples. Both initial gates had at least one such gap in every judged segment. This limits confidence even where the runner passes.

## Cache and attribution

The 4000 × 3000 document fits 16 × 12 padded RGBA tiles of 256² pixels, or 48 MiB resident textures. Budget another 48 MiB for transient replacements, about 19.2 MiB for the 2790 × 1800 client at 225% and 12.8 MiB for controls and overlays. The Skia resource limit is 128 MiB. There is no second resolution pyramid in this baseline. CPU storage and undo have separate budgets.

The first WGL profile measured Fit contact / hover median 1.495 / 2.153 ms, despite zero dirty tiles during hover. Caching an immutable Skia image until its tile changes brought this to 0.178 / 0.084 ms. At 200% the new medians were 0.118 / 0.032 ms. See [profile](profile0.txt) for tails, including a 1.131 ms maximum. These are CPU times submitting canvas commands on the render thread. They exclude presentation and scanout.


Stage 1 surface / fast, supplied bench host, stand-in, 3 commits, work p95 0.23 ms, max lift 0.13 ms, gap 33.24 ms. Native tester 1:1 contact / hover median 0.163 / 0.050 ms in profile1.txt.
Stage 1 complete / 7 of 7, [five brushes](../bench-results/1-20261215-125611-wgl.json), 26 commits, zero runner late, max gap 37.04 ms, work p95 up to 1.41 ms and max lift 1.03 ms. 16/16 measured segments exceed the separate monitor threshold.
2A WGL [gate](../bench-results/2A-20261215-130702-wgl.json) 35/35, 100 commits, max work p95 2.11 ms, max lift 0.86 ms, 36.46 ms maximum gap, all 50 segments over display threshold at least once. PF6 composite 0.301 ms, commit 0.012 ms. PF7 readback including settling 330.9 / 319.2 ms.

2B WGL [single trial](../bench-results/2B-20261215-132414-wgl.json) 7/7 with 24 commits, worst work p95 4.16 ms, worst lift 2.10 ms, worst gap 35.77 ms. All 14 judged segments over display threshold at least once. Each second and individual lift are in the raw segments. Fixed runner lacks independent upright/65°, long taper and stationary spray variants. Thumbnails-on default, no separate large-import or thumbnail cost measurement.

[Final gates and their limitations](Qualification.md) · [per-second work and lifts](final/largest.csv)
