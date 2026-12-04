# Removes what install.ps1 added (current user only). Pass -Settings to also delete %APPDATA%\MdReader.
param([switch]$Settings)
$cls = 'HKCU:\Software\Classes'
foreach ($k in "$cls\MdReader.Markdown", "$cls\Applications\MdReader.exe", "$cls\Directory\shell\MdReader") {
  if (Test-Path $k) { Remove-Item $k -Recurse -Force }
}
foreach ($ext in '.md', '.markdown') {
  $k = "$cls\$ext\OpenWithProgids"
  if (Test-Path $k) { Remove-ItemProperty -Path $k -Name 'MdReader.Markdown' -ErrorAction SilentlyContinue }
}
$lnk = Join-Path ([Environment]::GetFolderPath('Programs')) 'MD Reader.lnk'
if (Test-Path $lnk) { Remove-Item $lnk -Force }
if ($Settings) { Remove-Item (Join-Path $env:APPDATA 'MdReader') -Recurse -Force -ErrorAction SilentlyContinue }
Write-Host 'MD Reader shortcuts and file associations removed.'
