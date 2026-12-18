param([switch]$Test)
$ErrorActionPreference='Stop'
$unity='C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe'
$argsList='-batchmode -buildTarget Android -projectPath "'+$PSScriptRoot+'" -logFile "'+$PSScriptRoot+'\Builds\'
if($Test){$argsList+='play.log" -executeMethod Helion.Review.Begin'}else{$argsList+='android.log" -quit -executeMethod Helion.Assembly.Build'}
New-Item -ItemType Directory -Force "$PSScriptRoot/Builds"|Out-Null
$p=Start-Process -FilePath $unity -ArgumentList $argsList -WindowStyle Hidden -PassThru
$p.WaitForExit()
exit $p.ExitCode