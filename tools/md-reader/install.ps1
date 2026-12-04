# Adds MD Reader for the current user only (no administrator rights, nothing outside HKCU and the Start Menu):
#   - Start Menu shortcut "MD Reader"
#   - "Open with > MD Reader" for .md and .markdown files
#   - "Open in MD Reader" on folders (right-click a folder, "Show more options" on Windows 11)
# Undo everything with uninstall.ps1.
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe  = Join-Path $here 'bin\MdReader.exe'
if (-not (Test-Path $exe)) { throw "Build first: powershell -ExecutionPolicy Bypass -File `"$here\build.ps1`"" }

function Set-Key([string]$path, [string]$name, [string]$value) {
  if (-not (Test-Path $path)) { New-Item -Path $path -Force | Out-Null }
  if ($name -eq '') { Set-Item -Path $path -Value $value }
  else { New-ItemProperty -Path $path -Name $name -Value $value -PropertyType String -Force | Out-Null }
}

$cls = 'HKCU:\Software\Classes'
$open = "`"$exe`" `"%1`""

Set-Key "$cls\MdReader.Markdown" '' 'Markdown document'
Set-Key "$cls\MdReader.Markdown" 'FriendlyTypeName' 'Markdown document'
Set-Key "$cls\MdReader.Markdown\DefaultIcon" '' "`"$exe`",0"
Set-Key "$cls\MdReader.Markdown\shell\open\command" '' $open

Set-Key "$cls\Applications\MdReader.exe" 'FriendlyAppName' 'MD Reader'
Set-Key "$cls\Applications\MdReader.exe\shell\open\command" '' $open
foreach ($ext in '.md', '.markdown') {
  Set-Key "$cls\Applications\MdReader.exe\SupportedTypes" $ext ''
  Set-Key "$cls\$ext\OpenWithProgids" 'MdReader.Markdown' ''
}

Set-Key "$cls\Directory\shell\MdReader" '' 'Open in MD Reader'
Set-Key "$cls\Directory\shell\MdReader" 'Icon' "`"$exe`",0"
Set-Key "$cls\Directory\shell\MdReader\command" '' $open

$lnk = Join-Path ([Environment]::GetFolderPath('Programs')) 'MD Reader.lnk'
$sh = New-Object -ComObject WScript.Shell
$s = $sh.CreateShortcut($lnk)
$s.TargetPath = $exe
$s.WorkingDirectory = Split-Path $exe
$s.IconLocation = "$exe,0"
$s.Description = 'Lightweight Markdown reader'
$s.Save()

Write-Host 'Installed for the current user:'
Write-Host "  Start Menu:  $lnk"
Write-Host "  Open with:   right-click a .md file > Open with > MD Reader"
Write-Host "  Default app: Open with > Choose another app > MD Reader > Always"
