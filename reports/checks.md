# Evidence index

Physical screen runs are at 225%. Arithmetic runs cover 100, 125, 150, 175, 200, 225 and 300%. The fault column describes the counterexample. Only rows also named in the fault run log have executable fault evidence.

|ID|Test and assertion|Scale|Counterexample|
|---|---|---|---|
|WA1|Mapping.WA1 inspects >2 types per assembly and dependencies|independent|add UI dependency|
|WA2|Boundary.WA2 scans core sources for clock references|independent|read wall time|
|WA3|--replay draws converted samples independently and compares block bytes|physical|drop last stroke|
|AR2|WA1 + WA2 check project boundaries|independent|add platform reference|
|R1|Recordings.R1 compares every saved field|independent|rounded time|
|R2|Recordings.R2 loads 2070 readings and checks pressure range and first value|independent|ignore maximum|
|0A samples|Recordings.Ninety compares every row with the fast recording and verifies missing twist|independent|round positions|
|0A view|Mapping.WorkedExample maps (900,450) and (2600,400) both ways|seven|ignore offset|
|0B cancel|Raster.CancelRestoresEveryBlock retains identical references to unchanged blocks|independent|commit on cancel|
|0B display|--replay Partial1..3 compare canvas capture with cache rebuilt from every allocated document block|physical|omit changed blocks|
|WS1|L0.dpi-awareness checks PerMonitorV2|physical|unaware process|
|WS2|L0.window-placement compares work area with client|physical|oversize client|
|WS3|L1.surface-physical checks device extent|physical|size in DIPs|
|WS4|L1.surface-alignment checks integer origin|physical|fractional origin|
|WS5|L1.presentation-sampling measures marker centroids|physical|stretch supplied bitmap|
|V9|TestScreen checks all 60000 random and border pixels|physical|channel swap or stretch|
|WI1|L2.recording-subpixel, L3.conversion-snap|physical|round samples|
|WI2|L3.conversion-lossless compares mean turn|physical|snap to screen|
|WI3|L3.origin-tracks-window moves client|physical|cache origin|
|WI6|L0.gesture-query sends gesture message|physical|remove hook|
|WP1|TileChecks.WP1_PF3 and Profile count copied tiles|1 and 3, physical|drop dirty uploads|
|WP2|TileChecks.WP2 counts allocations after warm-up|independent|allocate each dab|
|WP3|--profile counts callbacks during idle second|physical|unconditional wake|
|WP4|--gate measures five trials with revision proof|physical|stall or drop stroke|
|WP5|--gate sustained alternating draw and hover|physical|increment revision during hover|
|WP6|Held spray from 2B only|physical|stop on idle pen|
|WP7|setup.graphics in both gates|physical|unreported backend|
|WP8|--profile times canvas draw on render thread|physical|uncached uploads|
|PF3|TileChecks.WP1_PF3 times a warmed 64-square change, no browser canvas context|1 and 3|copy entire canvas|
|PF5|fast in supplied runner|physical|stall while drawing|
|PF8|largestFit and largest200 in supplied runner|physical|expensive lift|
|I1|--inject compares arbitrary then calibrated target, delivered and mapped coordinates|physical|integer conversion|
|I2|WA3 and --inject replay measured samples|physical|different live rasterizer|
|I3|N/A, CSS touch-action is browser-specific|—|—|
|I12|N/A, web mouse ownership trap, WinPenKit only sends pen|—|—|
|I14|N/A, neither API predicts samples|—|—|
|S1|Geometry.S1 rectangle 5..14|independent|off by one|
|S2|Geometry.S2 half coverage|independent|round left|
|S3|Geometry.S3 12 centre lines <0.1 px|independent|binary disk|
|S4|Geometry.S4 area error <1%|independent|binary disk|
|C1 surface|Geometry.C1 byte multiplication and black over white|independent|divide by 256|
|C2 surface|Outline is outside the page, explicit overlay pixel proof pending|physical|write directly|
|C3 surface|BrushTests.B8_B9_C3 caps alpha|independent|add overlaps|
|C4 surface|CompareFull three cache rebuilds|physical|miss block|
|D1|WS3|physical|DIP sizing|
|D2|V9 random image, checkerboard covered separately in painter|physical|smoothing|
|D3|WorkedExample and WI3|seven|omit offset|
|D4|WS3 physical and arithmetic suite|seven|fractional sizing|
|D5|Geometry.D5 retains old ink and draws in new extent|independent|omit growth|
|B1|B1_B2_B7 split segments|independent|reset spacing|
|B2|B1_B2_B7 exact gap|independent|wrong carry|
|B3|B3 ramp|independent|omit interpolation|
|B4|B4_B5 timing equality|independent|time dab|
|B5|B4_B5 minimum|independent|zero minimum|
|B6|B6 hardware flood connectivity|independent|long spacing|
|B7|B1_B2_B7 still pen|independent|stamp every sample|
|B8|B8_B9_C3 flow|independent|cap flow|
|B9|B8_B9_C3 byte overlaps|independent|add dabs|
|I4|MouseEvent filters touch and right button, injection pending|physical|accept touch|
|I5|MouseEvent ignores mouse during pen, injection pending|physical|take over|
|I6|Raster and TestContacts discard|physical|commit cancel|
|I7|TestContacts switch resets|physical|leave active|
|I8|TestContacts recontact|physical|depend on barrel|
|I9|Ends.I9 no tail|independent|draw release|
|I10|TestTester Clear|physical|carry old stroke|
|I11|TestTester exit|physical|leave hover|
|I13|TestTester red|physical|ignore eraser|
|WI4|TestContacts ownership|physical|capture at entry|
|WI5|TestContacts switch|physical|skip reset|
|V1–8, V10–13|Views and Sampling exercise round trips, pivot, bounds, tilt, mirror and zoom|arithmetic|remove axis correction|
|C1–C15 shell|ShellCases runs each supplied check in dark and light, 2A and 2B|headless|shell faults not exhaustively run|
|L1–3|History, live composite over paper and opacity|core|ignore layer opacity|
|L4–7|History + LongSession + TwoDocuments, block restoration, pruning, independent document state|core/headless|lose blocks or remove budget|
|Q1–6|PressureCases filtering, final sample, local tail, transfer curve|core|bypass smoothing, skip catch-up, replay whole stroke, ignore curve|
|AA1–2|Tools compares edge widths including a one-pixel hard stamp|core|disable edge control|
|T1 and B10|Tools counts dabs and checks deposited alpha for elapsed time with spray off/on|core|spray on every sample|
|T2|Tools compares upright and 65° Pencil footprint|core|ignore tilt|
|T3|Artist samples on Alt without adding undo|headless|picker paints|
|T4|ImageTests ramp PNG import and transparent / paper exports|core + Skia|flatten transparency|
|T5|PainterChecks restores lower layer under rotated mirror and hold E|physical|paint white|
|T6|PreviewTests verifies settings, tinted erasing and empty undo|headless|preview adds undo|
|K1–2|Workflow 5832 RGB round trips and blue through gray|headless|discard hue|
|K3–4|Only six-digit hex, incomplete value and hue conversion asserted. Ring offset and short hex differ|partial|see 2B report|
|K5|Workflow valid and broken prefs and promoted paths|headless|forget favorites|
|K6–8|Artist exercises slots, swap, painting and picking|headless|picker paints|
|K9|Independent OKLab L calculation contrasts yellow and blue|math only|use HSV V|
|LM|ImageTests, WorkflowHistory, PanelAndMenu exercise locks, independent copies, order, right-click selection and undo|core/headless|duplicate shares pixels|
|WP6|T1 simulated elapsed time, no dedicated native stationary benchmark|partial|disable timer|
|PF6–7|Performance and native view readback|core/physical|redraw all tiles|
|I1–2|Arbitrary and calibrated traces, input sequence and final image comparison|physical 225%|round positions|

