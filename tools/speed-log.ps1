param([double]$Hz=59)
Set-Location "$PSScriptRoot/.."
$rows=foreach($file in Get-ChildItem bench-results/*.json | Sort-Object Name){
 $r=Get-Content $file -Raw | ConvertFrom-Json
 $displayHz=if($r.observations.primaryHz){[double]$r.observations.primaryHz}else{$Hz}
 foreach($w in $r.workloads){
  foreach($trial in $w.trials){
   foreach($seg in $trial.segments){
    if($seg.warmUp){continue}
    [pscustomobject]@{
     Stage=$r.app.stage;File=$file.Name;Renderer=$r.setup.graphics.backend;Scale=$r.setup.displayScale
     IdleHz=$r.setup.refresh.hz;Workload=$w.id;Trial=$trial.trial;Part=$seg.label;Seconds=$seg.seconds;Frames=$seg.frames
     Late=$seg.late.count;P95ms=$seg.intervals.p95;GapMs=$seg.intervals.max;Work95ms=$seg.appWork.p95
     WorstSecond=($seg.appWork.secondMeans|Measure-Object -Maximum).Maximum
     UpMs=($seg.strokes.penUpMs|Measure-Object -Maximum).Maximum
     Commits=($seg.strokes.proof.revisionStep|Measure-Object -Sum).Sum
     BenchPass=$seg.passed;DisplayGap=($seg.intervals.max -gt 1500/$displayHz)
     DisplayHz=$displayHz;DisplayLimitMs=1500/$displayHz;Variant=$r.observations.variant
     FocusExceptions=$r.observations.notForegroundAtOpenOrDeactivated;Tracing=$r.observations.tracing
     Brush=$seg.brush;Size=$seg.size;Failures=($seg.failures -join ' / ')
    }
   }
  }
 }
}
$rows | Export-Csv reports/speed.csv
$rows | Group-Object File | ForEach-Object {
 $g=$_.Group
 [pscustomobject]@{File=$_.Name;Parts=$g.Count;Failed=@($g|Where-Object {!$_.BenchPass}).Count
  Late=($g.Late|Measure-Object -Sum).Sum;OverDisplay=@($g|Where-Object DisplayGap).Count
  Gap=($g.GapMs|Measure-Object -Maximum).Maximum;Work95=($g.Work95ms|Measure-Object -Maximum).Maximum
  Up=($g.UpMs|Measure-Object -Maximum).Maximum;Commits=($g.Commits|Measure-Object -Sum).Sum}
} | Format-Table -AutoSize
