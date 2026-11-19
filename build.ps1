# Builds DAAS.exe from this repository.
#   .\build.ps1                      -> out\DAAS.exe
#   .\build.ps1 -Deploy <folder>     -> also copies it over <folder>\DAAS.exe (close DAAS first)
#
# Needs the .NET SDK (8+). The net48 reference assemblies come from NuGet, so no Visual Studio
# or .NET Framework Developer Pack is required.
param([string]$Deploy)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$dotnet = (Get-Command dotnet -ErrorAction SilentlyContinue).Source
if (-not $dotnet -and (Test-Path 'C:\dotnet\dotnet.exe')) { $dotnet = 'C:\dotnet\dotnet.exe' }
if (-not $dotnet) { throw 'dotnet SDK not found' }

& $dotnet build "$root\src\DAAS-cleaned.csproj" -c Release -v minimal
if ($LASTEXITCODE -ne 0) { throw 'BUILD FAILED' }

# MSBuild cannot embed the packed WinForms resources under their exact (whitespace / obfuscated)
# names, so they are added to the compiled exe afterwards with dnlib.
New-Item -ItemType Directory -Force "$root\out" | Out-Null
& "$root\tools\InjectRes.exe" "$root\src\bin\Release\net48\DAAS.exe" "$root\out\DAAS.exe" "$root\tools\inject_manifest.tsv" "$root\tools\res_extract"
if ($LASTEXITCODE -ne 0) { throw 'RESOURCE INJECTION FAILED' }
Write-Output "OK -> $root\out\DAAS.exe"

# Connector libraries that change with the broker platforms (MT4 / MT5 server updates): they go
# next to DAAS.exe in out\, into the update package (release.ps1) and into a -Deploy folder.
$runtimeLibs = @('mt5api.dll', 'MT4ServerAPI.dll')
foreach ($lib in $runtimeLibs) { Copy-Item "$root\lib\$lib" "$root\out\$lib" -Force }

if ($Deploy) {
	if (Get-Process DAAS -ErrorAction SilentlyContinue) { throw 'DAAS is running - close it before deploying' }
	Copy-Item "$Deploy\DAAS.exe" "$Deploy\DAAS.exe.bak" -Force -ErrorAction SilentlyContinue
	Copy-Item "$root\out\DAAS.exe" "$Deploy\DAAS.exe" -Force
	foreach ($lib in $runtimeLibs) {
		if ((Test-Path "$Deploy\$lib") -and (Get-FileHash "$Deploy\$lib").Hash -ne (Get-FileHash "$root\out\$lib").Hash) {
			Copy-Item "$Deploy\$lib" "$Deploy\$lib.bak" -Force
		}
		Copy-Item "$root\out\$lib" "$Deploy\$lib" -Force
	}
	Write-Output "Deployed to $Deploy (previous exe kept as DAAS.exe.bak, replaced connector DLLs as <name>.bak)"
}
