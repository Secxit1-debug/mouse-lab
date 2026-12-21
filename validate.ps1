$ErrorActionPreference='Stop'
foreach($t in 'AppearanceTest','ClickTest','MotionTest','ChromeTest','TimelineTest','FlowTest','XYTest','DeltaTest','ApexTest','ScopeTest','ViewTest','SensTest','PauseTest','CompareTest','Regression','CalmTest','Audit','ProTest','Test50','TransportTest','ABTest','ReviewTest','TierTest','Check','Verify','SensorTest'){
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /win32icon:MouseLab.ico "/main:Lab.$t" "/out:$t.exe" *.cs
if($LASTEXITCODE -ne 0){throw $t}
& ".\$t.exe" > "$t.log" 2>&1
if($LASTEXITCODE -ne 0){throw $t}
Write-Output "$t passed"
}










