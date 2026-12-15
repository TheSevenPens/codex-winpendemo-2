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

