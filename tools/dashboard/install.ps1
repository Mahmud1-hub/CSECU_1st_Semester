# Starts the folder watcher now and at every logon (a shortcut in your own Startup folder; no admin rights needed).
#   powershell -ExecutionPolicy Bypass -File tools\dashboard\install.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe  = Join-Path $here 'bin\Dashboard.exe'
if (-not (Test-Path $exe)) { & (Join-Path $here 'build.ps1') }
$lnk = Join-Path ([Environment]::GetFolderPath('Startup')) '1st Semester dashboard.lnk'
$sh = New-Object -ComObject WScript.Shell
$s = $sh.CreateShortcut($lnk)
$s.TargetPath = $exe; $s.Arguments = '--watch'; $s.WorkingDirectory = Split-Path $exe
$s.Description = 'Greets you the first time each day you open the 1st_Semester folder'
$s.IconLocation = "$exe,0"; $s.Save()
Start-Process $exe -ArgumentList '--watch'
Write-Host "watcher running; starts at logon via $lnk"
