# Builds the dashboard (bin\Dashboard.exe) with the C# compiler that ships with Windows (.NET Framework 4.8).
# No SDK, no packages, nothing downloaded.   powershell -ExecutionPolicy Bypass -File tools\dashboard\build.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $here 'src'
$bin  = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $bin | Out-Null
$fw  = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$refs = @(
  "$fw\WPF\PresentationCore.dll", "$fw\WPF\PresentationFramework.dll", "$fw\WPF\WindowsBase.dll",
  "$fw\System.Xaml.dll", "$fw\System.dll", "$fw\System.Core.dll", "$fw\Microsoft.CSharp.dll",
  "$fw\System.Web.Extensions.dll"
) | ForEach-Object { "/r:$_" }
$args2 = @('/nologo', '/target:winexe', '/optimize+', '/platform:anycpu', '/utf8output',
  "/out:$bin\Dashboard.exe", "/win32icon:$src\app.ico", "/win32manifest:$src\app.manifest") + $refs +
  (Get-ChildItem $src -Filter *.cs | ForEach-Object FullName)
& (Join-Path $fw 'csc.exe') @args2
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
Write-Host "built $bin\Dashboard.exe"
