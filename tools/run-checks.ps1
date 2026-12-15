param([switch]$Faults)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
dotnet build Pen.slnx -c Release
if($LASTEXITCODE){exit 1}
dotnet test Pen.slnx -c Release --no-build
if($LASTEXITCODE){exit 1}
foreach($stage in Get-ChildItem src/Pen.App.Stage* -Directory){
 foreach($mode in '--selftest','--replay'){
 & "$stage/bin/Release/net11.0-windows/$($stage.Name).exe" $mode
 if($LASTEXITCODE){exit $LASTEXITCODE}
 }
}
exit 0
