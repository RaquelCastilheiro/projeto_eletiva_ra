$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
if(!(Test-Path Builds/HELION_AR.apk)){throw "APK ausente"}
$dst=Join-Path (Split-Path $PSScriptRoot) "HELION_AR_1.5_Unity.zip"
if(Test-Path $dst){$dst=Join-Path (Split-Path $PSScriptRoot) ("HELION_AR_1.5_Unity_"+(Get-Date -Format yyyyMMddHHmmss)+".zip")}
$paths=@("Assets","Packages","ProjectSettings","Licenses","Build.ps1","Check.ps1","Release.ps1","Brand.ps1","Verify.py","ASSET_MANIFEST.csv","INVENTARIO_HELION.csv","Builds/Testes.txt","Builds/benchmark.txt","Builds/HELION_AR.apk","Builds/HELION_AR.apk.sha256")
$paths+=Get-ChildItem *.md,*.svg,Builds/*.png|ForEach-Object { Resolve-Path $_.FullName -Relative }
& tar.exe -a -cf $dst @paths
if($LASTEXITCODE){throw 'Erro ao criar ZIP'}
& tar.exe -tf $dst|Select-String 'HelionBootstrap.unity$|HELION_AR.apk$|README.md$'
Get-FileHash $dst