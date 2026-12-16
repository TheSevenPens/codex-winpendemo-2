# Live drawing regression · 15 December 2026

The first manual use after qualification exposed a crash and missing physical pen strokes. The earlier qualification describes the workloads exercised on that commit. It did not establish that a user could draw in the default configuration.

## What escaped

* Windows logged an unhandled ArgumentException in Stroke.Stamp. A right-edge dab on the 4000-pixel page had a clipped left coordinate of 4006 and a right coordinate of 4000. The padded tile still existed. Clamping within that reversed interval terminated the process. A 32 px Round dab centered at x=4023 reproduces the exact exception on the previous code. The new guard ignores empty intersections after advancing spacing. It does not truncate the input path.
* Stage 2B opened Wintab by default. The old injection test selected Avalonia Pointer directly. The ordinary Wintab session was never required to deliver a real pressure sample. A successful session start and an API switch could therefore coexist with a blank page. The cause on the physical tablet remains undetermined.
* A separate defect in the Faults configuration made an unrelated conditional interfere with the touch filter. The two switches now operate independently.

## Changes and checks

The painters prefer Wintab when available, reactivate an already active window's context, and periodically let WinPenKit check for lost contexts without requesting idle frames. When Avalonia reports canvas contact but Wintab supplies no contact within 40 ms, the painter keeps the buffered Windows samples and switches to Avalonia Pointer for that session. The status bar identifies the current API. F8 switches manually and saves that preference in normal launches. This fallback requires Windows pen events. It cannot recover a device that sends neither source.

[265 Release cases passed and 109 deliberate faults were caught](live-tests.txt). The regression suite now covers the reported coordinates, four brush types crossing all four edges and returning, and a captured left-mouse drag including undo. In a separate normal Release launch a desktop mouse drag crossed the right edge into the layers dock. The visible stroke and layer thumbnail updated, and one Ctrl+Z cleared both. F8 switched both directions in a separate test session without writing preferences.

The painter portion of run-checks.ps1 -Inject now uses --auto-input. Start with the normal API selection, send an explicit synthetic pen stroke, move the pointer clear of the stroke, and check 80 positions against the exact selected color both on the screen and in the layer. Leaving the pointer near the line initially gave 76 exact screen samples. Moving it away gave 80 with the same coordinates and no tolerance change. The synthetic device bypasses Wintab, so this is a reproducible silent-driver test. In both [2A](live-2A.txt) and [2B](live-2B.txt) it retained the first contact, delivered 110 points per path and committed once per path.

## Release decision

Require a normal launch, visible mouse and pen marks, edge crossing, undo, and a physical first stroke on the selected input API before calling a build ready for drawing. Record the API that actually supplied pressure. A synthetic fallback pass cannot sign off Wintab. The [previous speed report](Continuation.md) applies to the named earlier commit. No new speed claim is made here.
