$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$android='C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer'
$env:JAVA_HOME="$android\OpenJDK"
$bt="$android\SDK\build-tools\36.0.0"
$apk='Builds/HELION_AR.apk'
& "$bt\apksigner.bat" verify --verbose $apk
if($LASTEXITCODE){throw 'Assinatura inválida'}
& "$bt\aapt.exe" dump badging $apk|Select-String 'package:|sdkVersion|native-code|ar.core|camera|application-label:'
& "$android\SDK\platform-tools\adb.exe" devices
(Get-FileHash $apk).Hash|Set-Content "$apk.sha256"