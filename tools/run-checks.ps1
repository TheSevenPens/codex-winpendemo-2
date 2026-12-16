[CmdletBinding()]
param([switch]$Faults,[switch]$Inject,[switch]$Bench,[switch]$Gate,[switch]$Profile,[switch]$Quick,
      [string[]]$Stages=@(),[string]$Report='scratch/checks.txt')
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
New-Item -ItemType Directory -Force scratch | Out-Null
"Release checks $(Get-Date -Format o)" | Set-Content $Report
$script:result=0
function Invoke-Checked([string]$File,[string[]]$Arguments){
  if($File -ne 'dotnet'){
    "$(Get-Date -Format o) $File $Arguments" | Tee-Object -FilePath $Report -Append
  }
  & $File @Arguments 2>&1 | Tee-Object -FilePath $Report -Append
  if($LASTEXITCODE -eq 2 -and $File -ne 'dotnet'){exit 2}
  if($LASTEXITCODE){$script:result=$LASTEXITCODE}
}
Invoke-Checked dotnet @('build','Pen.slnx','-c','Release')
if($script:result){exit $script:result}
Invoke-Checked dotnet @('test','Pen.slnx','-c','Release','--no-build')
if($script:result){exit $script:result}
if($Faults){
 $previous=$env:PEN_FAULT
 try{
  $env:PEN_FAULT=$null
  Invoke-Checked dotnet @('build','Pen.slnx','-c','Faults')
  if($script:result){exit $script:result}
  foreach($case in Import-Csv tests/faults.csv){
    $env:PEN_FAULT=$case.Fault
    $exe="tests/Pen.$($case.Project).Tests/bin/Faults/net11.0-windows/Pen.$($case.Project).Tests.exe"
    $output=& $exe -noColor -method $case.Test 2>&1 | Out-String
    $caught=$LASTEXITCODE -eq 1 -and $output.Contains($case.Test) -and $output.Contains('[FAIL]')
    "Fault $($case.Fault) -> $($case.Test) caught=$caught" | Tee-Object -FilePath $Report -Append
    if(!$caught){$output | Tee-Object -FilePath $Report -Append; $script:result=1}
  }
 }finally{$env:PEN_FAULT=$previous}
}
if(!$Quick){
 foreach($stage in Get-ChildItem src/Pen.App.Stage* -Directory){
  $id=$stage.Name.Substring('Pen.App.Stage'.Length)
  if($Stages.Count -and $id -notin $Stages){continue}
  $exe="$stage/bin/Release/net11.0-windows/$($stage.Name).exe"
  if($Profile){Invoke-Checked $exe @('--selftest','--profile')}
  else{Invoke-Checked $exe @('--selftest')}
  Invoke-Checked $exe @('--replay')
  if($Inject){
   Write-Output "Running --inject in Stage $id. Synthetic pen stops on loss of foreground."
   if($id -in '2A','2B'){Invoke-Checked $exe @('--selftest','--inject','--auto-input')}
   else{Invoke-Checked $exe @('--selftest','--inject')}
  }
  if($Gate){Invoke-Checked $exe @('--bench','--gate')}
  elseif($Bench){Invoke-Checked $exe @('--bench')}
 }
}
exit $script:result
