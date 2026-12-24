$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $compiler)) { throw '.NET Framework 4.x compiler required.' }
$source = @(Get-ChildItem "$PSScriptRoot\src\*.cs" | ForEach-Object FullName)
New-Item -ItemType Directory -Force "$PSScriptRoot\dist" | Out-Null
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /warnaserror+ /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/win32manifest:$PSScriptRoot\app.manifest" "/win32icon:$PSScriptRoot\MatrixRain.ico" "/out:$PSScriptRoot\dist\MatrixRain.scr" $source
if ($LASTEXITCODE -ne 0) { throw "Build failed: $LASTEXITCODE" }
