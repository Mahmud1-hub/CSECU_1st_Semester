# Stops the folder watcher and removes it from logon. Nothing else is touched.
$lnk = Join-Path ([Environment]::GetFolderPath('Startup')) '1st Semester dashboard.lnk'
if (Test-Path $lnk) { Remove-Item $lnk }
$exe = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) 'bin\Dashboard.exe'
Get-CimInstance Win32_Process -Filter "Name='Dashboard.exe'" |
  Where-Object { $_.ExecutablePath -eq $exe -and $_.CommandLine -like '*--watch*' } |
  ForEach-Object { Stop-Process -Id $_.ProcessId }
Write-Host "watcher stopped and removed from logon"
