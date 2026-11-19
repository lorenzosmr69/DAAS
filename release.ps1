# Publishes a DAAS update as a GitHub release that running DAAS instances pick up (Update menu,
# Telegram /update, `daas update`).
#   .\release.ps1 -Notes "What changed"          (or -NotesFile notes.md)
#   .\release.ps1 -NotesFile notes.md -Draft     creates a draft release (not offered to DAAS until published)
#   .\release.ps1 -Notes "..." -Version 1.1.12   releases as 1.1.12 (used by .github/workflows/release.yml)
#
# The version is AssemblyInformationalVersion in src\Properties\AssemblyInfo.cs (bump it first), or
# -Version, which is stamped into AssemblyInfo.cs for the build and restored afterwards so the exe
# reports exactly the released version (otherwise DAAS would offer the same update again).
# Builds out\DAAS.exe (no deploy), zips it with mt5api.dll and MT4ServerAPI.dll as out\release\DAAS-update.zip (all at the root),
# and creates release v<version> in faustodimarco/DAAS-releases with the zip's sha256 as the last
# line of the notes ("sha256: <hex>": DAAS refuses a download that does not match). Tags the local
# repository v<version>; nothing is pushed. gh uses its login, or GH_TOKEN when set (CI).
param([string]$Notes, [string]$NotesFile, [switch]$Draft, [string]$Version)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$repo = 'faustodimarco/DAAS-releases'

function Find-Tool([string]$name, [string]$fallback) {
	$cmd = Get-Command $name -ErrorAction SilentlyContinue
	if ($cmd) { return $cmd.Source }
	if (Test-Path -LiteralPath $fallback) { return $fallback }
	throw "$name not found (looked on PATH and at $fallback)"
}
$gh = Find-Tool 'gh' 'C:\Program Files\GitHub CLI\gh.exe'
$git = Find-Tool 'git' 'C:\Program Files\Git\cmd\git.exe'

if (-not $Notes -and -not $NotesFile) { throw 'give the release notes: -Notes "text" or -NotesFile file' }
if ($Notes -and $NotesFile) { throw 'use either -Notes or -NotesFile, not both' }
if ($NotesFile) {
	if (-not (Test-Path -LiteralPath $NotesFile)) { throw "notes file not found: $NotesFile" }
	$Notes = [System.IO.File]::ReadAllText((Resolve-Path -LiteralPath $NotesFile).ProviderPath)
}
$Notes = $Notes.Trim()
if (-not $Notes) { throw 'the release notes are empty' }

$infoFile = "$root\src\Properties\AssemblyInfo.cs"
$infoBytes = [System.IO.File]::ReadAllBytes($infoFile)
$infoOriginal = [System.IO.File]::ReadAllText($infoFile)
if ($infoOriginal -notmatch 'AssemblyInformationalVersion\("([^"]+)"\)') { throw 'AssemblyInformationalVersion not found in src\Properties\AssemblyInfo.cs' }
$ver = $Matches[1]
if ($Version) {
	$Version = $Version.Trim().TrimStart('v', 'V')
	if ($Version -notmatch '^\d+(\.\d+){1,3}$') { throw "-Version must look like 1.2 or 1.2.3, got '$Version'" }
	$ver = $Version
}
$tag = "v$ver"
Write-Output "Releasing DAAS $tag"

# Already released? `gh release view` succeeds only when the release exists (non-zero = not yet released).
$ErrorActionPreference = 'Continue'   # gh writes "release not found" to stderr, which would be fatal under 'Stop'
& $gh release view $tag --repo $repo *> $null
$released = ($LASTEXITCODE -eq 0)
$ErrorActionPreference = 'Stop'
if ($released) { throw "$tag is already released: bump AssemblyInformationalVersion in src\Properties\AssemblyInfo.cs first" }

$dirty = & $git -C $root status --porcelain
if ($dirty) { Write-Warning 'the git working tree has uncommitted changes; the release is built from them' }

try {
	if ($Version) {
		$stamped = $infoOriginal -replace 'AssemblyInformationalVersion\("[^"]+"\)', "AssemblyInformationalVersion(""$ver"")"
		[System.IO.File]::WriteAllText($infoFile, $stamped, (New-Object System.Text.UTF8Encoding($false)))
	}
	& "$root\build.ps1"
	if ($LASTEXITCODE -ne 0) { throw 'build.ps1 failed' }
}
finally {
	if ($Version) { [System.IO.File]::WriteAllBytes($infoFile, $infoBytes) }
}
if (-not (Test-Path -LiteralPath "$root\out\DAAS.exe")) { throw 'out\DAAS.exe was not built' }
$built = (Get-Item -LiteralPath "$root\out\DAAS.exe").VersionInfo.ProductVersion
if (($built -split '\+')[0] -ne $ver) { throw "out\DAAS.exe reports version '$built', expected '$ver'" }

$releaseDir = "$root\out\release"
New-Item -ItemType Directory -Force $releaseDir | Out-Null
$zip = "$releaseDir\DAAS-update.zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
# DAAS.exe plus the MT4 / MT5 connector libraries (build.ps1 puts them in out\): the updater copies
# every file of the package into the installation.
$package = @("$root\out\DAAS.exe", "$root\out\mt5api.dll", "$root\out\MT4ServerAPI.dll")
foreach ($p in $package) { if (-not (Test-Path -LiteralPath $p)) { throw "$p was not built" } }
Compress-Archive -LiteralPath $package -DestinationPath $zip
$sha = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
Write-Output "DAAS-update.zip sha256 $sha"

$bodyFile = "$releaseDir\notes.md"
[System.IO.File]::WriteAllText($bodyFile, $Notes + "`n`n---`nsha256: $sha", (New-Object System.Text.UTF8Encoding($false)))

$ghArgs = @('release', 'create', $tag, $zip, '--repo', $repo, '--title', "DAAS $tag", '--notes-file', $bodyFile)
if ($Draft) { $ghArgs += '--draft' }
& $gh @ghArgs
if ($LASTEXITCODE -ne 0) { throw 'gh release create failed' }

& $git -C $root tag $tag
if ($LASTEXITCODE -ne 0) { Write-Warning "could not create the local git tag $tag (release is published)" }

Write-Output "Released: https://github.com/$repo/releases/tag/$tag"
if ($Draft) { Write-Output 'It is a draft: publish it on GitHub to make DAAS offer it.' }
