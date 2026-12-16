# Evidence index

[Qualification](Continuation.md) · [All named defects and their targets](../tests/faults.csv) · [Release and Faults transcript](continuation/complete.txt) · [Extra 1:1 negative control](continuation/translation.txt)

Seven means arithmetic at 100%, 125%, 150%, 175%, 200%, 225% and 300%. Screen means the native 225% display. Headless uses Avalonia with Skia at 100%. Core tests work in document pixels, independent of the monitor. Counterexamples describe the defect the assertion addresses. The fault transcript and shell cases distinguish executed faults from descriptions. The two I14 prediction mutations have no Windows input path in this app. The independent [JS fixture](../tests/golden/generate.mjs) calculates fractional dab coverage using the guide equations. It uses no reference app code.

|ID|Test and assertion|Scale|Counterexample or boundary|
|---|---|---|---|
|WA1|Mapping.WA1 inspects type counts and both sets of assembly references|core|UI dependency|
|WA2|Boundary.WA2 scans core for date and timer reads|core|read a clock during drawing|
|WA3|Replay each bundled recording into direct core and window, compare every block|screen|lose a captured reading|
|AR1|Architecture.AR1 desktop and tablet actions produce identical ink and tools|headless|ignore origin or bypass eraser hold|
|AR2|ViewReference.AR2 scans both core projects for platform calls|core|read keyboard directly|
|AR3|Architecture.AR3 holds from two sources until last release|headless|one source releases both|
|AR4|Architecture.AR4 compares shortcut, slider and snapshot size|headless|stale slider|
|AR5|Recovery.AR5 abort after second tile, restore state and reach older edits|core|leave partial undo|
|WS1|L0.dpi-awareness checks process DPI context|screen|unaware process|
|WS2|L0.window-placement checks the work area|screen|client out of bounds|
|WS3|L1.surface-physical verifies device extent|screen|size in DIPs|
|WS4|L1.surface-alignment checks integer origin|screen|fractional origin|
|WS5|L1.presentation-1to1 and sampling compare marker spacing and centroids|screen|stretch image|
|WI1|L2.recording-subpixel and L3.conversion-snap|screen|round samples|
|WI2|L3.conversion-lossless checks mean turn angle|screen|quantize points|
|WI3|L3.origin-tracks-window moves the window then remaps|screen|cache origin|
|WI4|TestContacts, Contacts.WI4_I8_I9 start outside vs cross dock|screen + core|ignore dock ownership|
|WI5|TestContacts cancels contact, switches sessions and verifies first mark|screen|reuse captured stroke|
|WI6|L0.gesture-query sends native query|screen|omit hook|
|WP1|TileChecks.WP1_PF3 and profile count copied tiles and verify zero on hover|100%, 300%, screen|drop dirty uploads|
|WP2|TileChecks.WP2 measures fast stroke after four warmups, all ten tips under 65536 bytes|core + bitmap upload|allocate alpha every stroke|
|WP3|Profile counts frame callbacks during idle second|screen|unconditional wake|
|WP4|Bench --gate checks five trials of each workload|screen|late frame or missed lift|
|WP5|sustained alternating draw and hover for one minute per trial|screen|pause or missing revision|
|WP6|HoldSpray counts frames and alpha over two seconds then checks idle|screen|no dabs between reports|
|WP7|setup.graphics in WGL and ANGLE runs|screen|report wrong backend|
|WP8|Profile measures canvas commands on render thread at Fit and 200% for contact and hover|screen|recreate every texture|
|PF3|TileChecks.WP1_PF3 500 warmed changes under 0.5 ms mean|100%, 300%|full canvas copies|
|PF5|fast in supplied runner|screen|app work over budget|
|PF6|Performance.PF6 times composite and commit, no dirt added on lift|core|mark entire stroke again|
|PF7|Performance.PF7 and VerifyView inspect changed blocks and native transform|core + screen|invalidate entire document|
|PF8|largestFit and largest200 plus supplemental tilt, taper and held cases|screen|late callback or costly release|
|R1|Recordings.R1 round-trips every field including fractional microseconds|core|rounded time|
|R2|Recordings.R2 verifies 2070 readings, range and first pressure. TipMask checks CSV tip bit|core|wrong pressure range or barrel mapping|
|S1|Geometry.S1 10 by 10 rectangle at 5,5|core|inclusive right edge|
|S2|Geometry.S2 exactly half on two pixels|core|round left edge|
|S3|Geometry.S3 ideal center within 0.1 pixel at 12 angles|core|snap line start|
|S4|Geometry.S4 area within 1%, Golden compares 1024 alpha bytes|core|binary coverage|
|C1 surface|Geometry.C1 black over white and every pair of byte factors|core|divide by 256|
|C2 surface|Interactive.C2 captures overlay and identical cleared patch|headless|omit outline|
|C3 surface|BrushReference.C3 repeated dabs remain at 0.5|core|opaque brush|
|C4 surface|Integration.C4 compares each pixel through live changes, undo and redo. Partial1–3 compare full rebuilds|core + screen|skip changed tiles|
|D1|DisplayMath.D1 checks backing extent|seven|use DIPs|
|D2|TestScreen checks every cell in 128 by 128 checkerboard|screen|filter 1:1|
|D3|DisplayMath.D3 maps both corners and fractional point, Mapping.WorkedExample checks rotated example|seven|drop canvas offset|
|D4|DisplayMath.D4 checks integral device origin|seven|fractional layout|
|D5|Geometry.D5 grows the page and draws past old extent|core|omit growth|
|B1|BrushReference.B1 one segment vs 100|core|reset carry|
|B2|BrushReference.B2 every gap 1.375|core|round spacing|
|B3|BrushTests.B3 compares each diameter on pressure ramp|core|step pressure|
|B4|BrushReference.B4 same bytes and float alpha with and without 30 ms stall|core|add time dab|
|B5|BrushReference.B5 low pressure floor and gaps|core|zero minimum|
|B6|BrushTests.B6 flood fill reaches every hardware dab|core|three diameter spacing|
|B7|BrushReference.B7 repeats at one point then moves|core|duplicate still dabs|
|B8|BrushReference.B8 single dab 0.3 and overlapping flow above 0.95|core|ignore flow|
|B9|BrushReference.B9 crossing 0.2, second stroke 0.36|core|source-over within one stroke|
|B10|BrushReference.B10 count and deposited alpha at rate 100 and 0|core|ignore rate|
|I1|Inject compares aim, delivery and mapping on arbitrary and calibrated paths|screen|round coordinates|
|I2|Inject and Play compare with independent direct painting|screen|drop samples|
|I3|Browser touch-action inapplicable, see I4|—|no CSS|
|I4|Interactive.I4 rejects touch and right mouse|headless|accept touch|
|I5|Interactive.I5 ignores a different mouse mid-pen|headless|transfer ownership|
|I6|Interactive.I6 restores original pixels on cancel|headless|commit cancelled stroke|
|I7|Interactive.I7 loses capture and starts again|headless|leave capture active|
|I8|ViewReference.I8 two pressure contacts with barrel held|core|barrel blocks contact|
|I9|Ends.I9 no tail to release point|core|paint release|
|I10|Interactive.I10 Clear suppresses held input until next contact|headless|resume old stroke|
|I11|Interactive.I11 removes outline on exit|headless|keep outline|
|I12|Interactive.I12 mouse hover followed by pen|headless|hover locks ownership|
|I13|Interactive.I13 rear end red, tip normal|core|ignore eraser bit|
|I14|No predictions delivered or rendered|—|two web prediction faults inapplicable|
|V1|ViewReference.V1 500 randomized round trips|seven|wrong inverse|
|V2|ViewReference.V2 fixes pivot through zoom, rotation and flip|seven|zoom at origin|
|V3|ProjectView.V3 compares Skia projection with expected device coordinates|seven|omit flip and rotation|
|V4|ViewReference.V4 pixel centers after quarter turns|seven|unsnapped pan|
|V5|ViewReference.V5 plus native checkerboard at 4x and 0.25x|seven + screen|smooth enlarged image|
|V6|ViewReference.V6 transformed tilt and twist|seven|skip rotation|
|V7|ViewReference.V7 transformed pen line lands on expected pixels|seven|use raw position|
|V8|ViewReference.V8 compares ellipse second moments after view rotation|seven|unchanged tilt|
|V9|ProjectView.V9 and TestScreen compare 60,000 pixels, plus exact pan and filter state|headless + screen|fractional pan and linear sampling|
|V10|ViewReference.V10 zoom ladder stops at 100% from either side|core|skip 1|
|V11|ViewReference.V11 48 steps stay in range|core|unbounded angle|
|V12|ViewReference.V12 vertical reflection changes position and axis|seven|ignore Y flip|
|V13|ProjectView.V13 hide panels, center survives within a pixel|headless|omit resize compensation|
|L1|Layers.L1 half-opacity composite then hide|core|ignore opacity|
|L2|Layers.L2 erase red to reveal blue|core|paint over lower layer|
|L3|Layers.L3 byte equality before and after committing crossed mark|core|multiply opacity twice|
|L4|Layers.L4 restore and redo pixel buffers|core|skip tile swap|
|L5|Layers.L5 small dot on 12 MP document costs at most four blocks|core|full layer copy|
|L6|Layers.L6 opacity drag then visibility, undo both|core|omit property history|
|L7|History.L7 counts deleted layer and budget, LongSession.Edits restores 50 of 203 edits|core|ignore deletion cost|
|Q1|Pipeline.Q1 endpoints, midpoint, bend and monotonicity|core|no dead zone|
|Q2|Pipeline.Q2 pressure noise reduction and identity at zero|core|ignore pressure smoothing|
|Q3|Pipeline.Q3 position noise reduction and identity at zero|core|ignore position smoothing|
|Q4|PressureCases.Q4 reaches last contact and skips lift point|core|omit catch-up|
|Q5|Pipeline.Q5 and PressureCases.Q5 compare local and full redraw, both ends, floor, crossing, spacing and endpoint|core|five taper mutations plus full repaint|
|Q6|Pipeline.Q6 entire low-pressure line blank|core|minimum ink inside dead zone|
|T1|Tools.T1 spray off by default and builds when enabled|core|spray on by default or only on reports|
|T2|Tools.T2 upright vs 65° aspect ratio|core|ignore lean|
|T3|Artist.T3 picks with Alt and preserves history|headless|picker paints|
|T4|ImageTests.T4 import ramp, hide sketch, export partial, white and clear pixels|Skia|stale export or remove transparency|
|T5|Interactive.T5, Integration.Crossing, PainterChecks verify brush independence, 0/16/32 widths and restored brush|headless + screen|shared curve or permanent eraser|
|T6|Commands.T6, PreviewTests.T6 drag both nodes at three window sizes, erase preview without history|headless|cross nodes or create undo|
|AA1|Tools.AA1 hard 1 and 7 px tips|core|soften None|
|AA2|Tools.AA2 strictly increasing partial coverage counts|core|identical edges|
|LP1|Interactive.LP1 alternating checker, paper and undo|headless|draw paper when hidden|
|LM1|Interactive.LM1 checks pixels, stack, selection and visible thumbnails after every undo and redo|headless|stale thumbnail|
|LM2|Interactive.LM2 duplicates, moves and erases copy, checks entire history|headless|shared pixels|
|LM3|Interactive.LM3 rejected changes and notices|headless|ignore layer lock|
|LM4|Interactive.LM4 alpha-preserving paint and blocked eraser|headless|ignore alpha lock|
|K1|Workflow.K1 5832 RGB round trips|headless|quantized HSV|
|K2|Workflow.K2 retains hue 210 through gray|headless|reset hue|
|K3|PaletteTests.K3 Enter, Tab, short and malformed values|headless|ignore short hex|
|K4|PaletteTests.K4 ring angles, zone hold, corners and clamping|headless|red at noon|
|K5|PaletteTests.K5 and Reload tap, drag, menu, persisted and damaged prefs|headless|ignore menu or omit favorites|
|K6|Interactive.K6 exact dab and unchanged slots|headless|modify favorite on paint|
|K7|Interactive.K7 press X twice|headless|broken swap|
|K8|Interactive.K8 exact pick with no paint across three themes|headless|sample paper|
|K9|Workflow.K9 independent OKLab lightness bounds for yellow, blue and white|math|use HSV value|
|C1 shell|ShellCases.Contract and Commands.Negative check dock width|headless|wideDock|
|C2 shell|ShellCases.Contract and Commands.Negative check shortcut|headless|noShortcut|
|C3 shell|ShellCases.Contract and Commands.Negative check tooltip|headless|noTip|
|C4 shell|ShellCases.Contract and Commands.Negative check row height|headless|tallRows|
|C5 shell|ShellCases.Contract and Commands.Negative check number width|headless|narrowField|
|C6 shell|ShellCases.Contract and Commands.Negative check stable canvas|headless|statusPushes|
|C7 shell|ShellCases.Contract and Commands.Negative check menu bounds|headless|menuOffscreen|
|C8 shell|ShellCases.Contract and Commands.Negative check outside tap|headless|tapThrough|
|C9 shell|ShellCases.Contract and Commands.Negative check registry collisions|headless|clash|
|C10 shell|ShellCases.Contract and Commands.Negative check theme isolation|headless|themeLeak|
|C11 shell|ShellCases.Contract and Commands.Negative check minimum window|headless|minCut|
|C12 shell|ShellCases.Contract and Commands.Negative check field typing|headless|keysInFields|
|C13 shell|ShellCases.Contract and Commands.Negative check row reuse|headless|rebuildRows|
|C14 shell|ShellCases.Contract and Commands.Negative check document dimensions|headless|noDocSize|
|C15 shell|ShellCases.Contract and Commands.Negative check paint/erase location|headless|paintEraseLeft|
