$ErrorActionPreference='Stop'
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path "$PSScriptRoot/Release/XMouse.exe").Path))
$t=$asm.GetType('Lab')
$flags=[Reflection.BindingFlags]'NonPublic,Instance,Public'
$f=[Activator]::CreateInstance($t,$true)
try{
 $t.GetField('rate',$flags).SetValue($f,[int]1000)
 $move=$t.GetMethod('move',$flags)
 $roll=$t.GetMethod('rolling',$flags)
 foreach($case in 0,1,2){
 $null=$t.GetMethod('clear',$flags).Invoke($f,$null)
 for($i=1;$i -le 4000;$i++){
 if($case -ne 0 -and $i -gt 2000 -and $i -le 2600){continue}
 $v=10
 if($case -eq 2 -and (($i -gt 1960 -and $i -le 2000) -or ($i -gt 2600 -and $i -le 2640))){$v=2}
 $null=$move.Invoke($f,@([double]$i,$v,0))
 }
 $null=$t.GetMethod('classify',$flags).Invoke($f,$null)
 $report=$t.GetMethod('markReport',$flags).Invoke($f,$null)
 $values=foreach($x in 2000,2125,2250,2600,2725,2850){$roll.Invoke($f,@([double]$x))}
 $expected=if($case -eq 0){'1000,1000,1000,1000,1000,1000'}else{'1000,500,0,0,500,1000'}
 if(($values -join ',') -ne $expected -or $t.GetField('likelyCount',$flags).GetValue($f) -ne [int]($case -eq 2) -or $t.GetField('marks',$flags).GetValue($f).Count -ne [int]($case -ne 0)){throw "case $case failed"}
 Write-Output "Case $case PASS $values $report"
 }
}finally{$f.Dispose()}

