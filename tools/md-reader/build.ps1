# Builds MD Reader (bin\MdReader.exe) with the C# compiler that ships with Windows (.NET Framework 4.8).
# No SDK or Visual Studio is needed. NuGet packages are downloaded once into .\packages and checked
# against pinned SHA-256 hashes before use.
#   powershell -ExecutionPolicy Bypass -File tools\md-reader\build.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $here 'src'
$pkg  = Join-Path $here 'packages'
$bin  = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $pkg, $bin | Out-Null

$packages = @(
  @{ Id = 'markdig';                                Ver = '1.6.0'; Dll = 'Markdig.dll';                                Sha = '5a41668881b286aa531ad37b5c9d4c88bf68da5df1cec9f128f4fce08e510bb2' }
  @{ Id = 'wpfmath';                                Ver = '2.1.0'; Dll = 'WpfMath.dll';                                Sha = '37622fa45d0dd18a312744eed4da8bf55a7b297606be87169c2bedb443eb7bad' }
  @{ Id = 'xamlmath.shared';                        Ver = '2.1.0'; Dll = 'XamlMath.Shared.dll';                        Sha = 'e64a64e7a1827b8186c79a78cac50cf118a02009341e109a89c02808f5d5bc8f' }
  @{ Id = 'system.memory';                          Ver = '4.6.3'; Dll = 'System.Memory.dll';                          Sha = '26078aeb758c9ae985e8bf851f973026061da6a5eb4837204d0c2d2204c72955' }
  @{ Id = 'system.buffers';                         Ver = '4.6.1'; Dll = 'System.Buffers.dll';                         Sha = 'b00451e91d016fbec091ad1e361f3a7015e1d91d4047f7e48a74455b2a673d79' }
  @{ Id = 'system.numerics.vectors';                Ver = '4.6.1'; Dll = 'System.Numerics.Vectors.dll';                Sha = '2bc500a86dcb02f2032d6d877f9e2d6e9e4a79080e57239b4198679d4031f2c7' }
  @{ Id = 'system.runtime.compilerservices.unsafe'; Ver = '6.1.2'; Dll = 'System.Runtime.CompilerServices.Unsafe.dll'; Sha = '5f6a7f53af3465f92beb6da873ebe0e496206c313313b98badee4355a6b25937' }
)

Add-Type -AssemblyName System.IO.Compression.FileSystem
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
foreach ($p in $packages) {
  $file = Join-Path $pkg ("{0}.{1}.nupkg" -f $p.Id, $p.Ver)
  if (-not (Test-Path $file)) {
    $url = "https://api.nuget.org/v3-flatcontainer/{0}/{1}/{0}.{1}.nupkg" -f $p.Id, $p.Ver
    Write-Host "download $($p.Id) $($p.Ver)"
    Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $file
  }
  $hash = (Get-FileHash -Algorithm SHA256 $file).Hash.ToLower()
  if ($hash -ne $p.Sha) { Remove-Item $file; throw "hash mismatch for $($p.Id) $($p.Ver): got $hash" }
  $zip = [IO.Compression.ZipFile]::OpenRead($file)
  try {
    $entry = $zip.Entries | Where-Object { $_.FullName -eq "lib/net462/$($p.Dll)" } | Select-Object -First 1
    if (-not $entry) { throw "lib/net462/$($p.Dll) not found in $file" }
    [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $bin $p.Dll), $true)
  } finally { $zip.Dispose() }
}

$fw  = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fw 'csc.exe'
$refs = @(
  "$fw\WPF\PresentationCore.dll", "$fw\WPF\PresentationFramework.dll", "$fw\WPF\WindowsBase.dll",
  "$fw\System.Xaml.dll", "$fw\System.dll", "$fw\System.Core.dll", "$fw\System.Xml.dll",
  "$fw\System.Windows.Forms.dll", "$fw\WPF\ReachFramework.dll", "$fw\WPF\System.Printing.dll",
  "$bin\Markdig.dll", "$bin\WpfMath.dll", "$bin\XamlMath.Shared.dll", "$bin\System.Memory.dll"
) | ForEach-Object { "/r:$_" }

$cscArgs = @('/nologo', '/target:winexe', '/optimize+', '/platform:anycpu', '/utf8output',
  "/out:$bin\MdReader.exe", "/win32icon:$src\app.ico", "/win32manifest:$src\app.manifest",
  "/resource:$src\Styles.xaml,MdReader.Styles.xaml") + $refs + (Get-ChildItem $src -Filter *.cs | ForEach-Object FullName)
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
Copy-Item "$src\app.config" "$bin\MdReader.exe.config" -Force
Write-Host "built $bin\MdReader.exe"
