# Builds the Microsoft Store package: build\store\BoardScout-<version>-store-x64.msix.
# The package is unsigned on purpose: the Store signs it. To try it on this PC, turn on Developer Mode and
# register build\store\layout\AppxManifest.xml with Add-AppxPackage -Register.
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'src\BoardScout.App\BoardScout.App.csproj'
$version = ([xml](Get-Content -LiteralPath $project -Raw)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw "No <Version> found in $project" }

$store = Join-Path $PSScriptRoot 'build\store'
$layout = Join-Path $store 'layout'
$msix = Join-Path $store "BoardScout-$version-store-x64.msix"
if (Test-Path -LiteralPath $layout) { Remove-Item -LiteralPath $layout -Recurse -Force }
New-Item -ItemType Directory -Force -Path $layout | Out-Null

# A plain self-contained folder: no single file, so nothing is unpacked to a temp folder at start.
& dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false `
    -p:EnableCompressionInSingleFile=false -p:PublishTrimmed=false -m:2 -o $layout
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }
if (Test-Path -LiteralPath (Join-Path $layout 'Data')) { throw 'A Data folder is in the package layout.' }

Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'store\Assets') -Destination $layout -Recurse -Force
[xml]$manifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'store\AppxManifest.xml') -Raw
$manifest.Package.Identity.Version = "$version.0"
$manifest.Save((Join-Path $layout 'AppxManifest.xml'))

$makeappx = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\makeappx.exe" |
    Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
if (-not $makeappx) { throw 'makeappx.exe not found: install the Windows SDK.' }
& $makeappx.FullName pack /o /d $layout /p $msix
if ($LASTEXITCODE -ne 0) { throw "makeappx failed with exit code $LASTEXITCODE" }
Write-Host "Store package: $msix" -ForegroundColor Green
