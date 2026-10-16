# Publishes a DAAS update as a GitHub release that running DAAS instances pick up (Update menu,
# Telegram /update, `daas update`).
#   .\release.ps1 -Notes "What changed"          (or -NotesFile notes.md)
#   .\release.ps1 -NotesFile notes.md -Draft     creates a draft release (not offered to DAAS until published)
#
# The version is AssemblyInformationalVersion in src\Properties\AssemblyInfo.cs; bump it first.
# Builds out\DAAS.exe (no deploy), zips it as out\release\DAAS-update.zip (DAAS.exe at the root),
# and creates release v<version> in faustodimarco/DAAS-releases with the zip's sha256 as the last
# line of the notes ("sha256: <hex>": DAAS refuses a download that does not match). Tags the local
# repository v<version>; nothing is pushed.
param([string]$Notes, [string]$NotesFile, [switch]$Draft)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$repo = 'faustodimarco/DAAS-releases'
$gh = 'C:\Program Files\GitHub CLI\gh.exe'
$git = 'C:\Program Files\Git\cmd\git.exe'

if (-not $Notes -and -not $NotesFile) { throw 'give the release notes: -Notes "text" or -NotesFile file' }
if ($Notes -and $NotesFile) { throw 'use either -Notes or -NotesFile, not both' }
if ($NotesFile) {
	if (-not (Test-Path -LiteralPath $NotesFile)) { throw "notes file not found: $NotesFile" }
	$Notes = [System.IO.File]::ReadAllText((Resolve-Path -LiteralPath $NotesFile).ProviderPath)
}
$Notes = $Notes.Trim()
if (-not $Notes) { throw 'the release notes are empty' }
if (-not (Test-Path -LiteralPath $gh)) { throw "GitHub CLI not found: $gh" }

$info = Get-Content -LiteralPath "$root\src\Properties\AssemblyInfo.cs" -Raw
if ($info -notmatch 'AssemblyInformationalVersion\("([^"]+)"\)') { throw 'AssemblyInformationalVersion not found in src\Properties\AssemblyInfo.cs' }
$ver = $Matches[1]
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

& "$root\build.ps1"
if ($LASTEXITCODE -ne 0) { throw 'build.ps1 failed' }
if (-not (Test-Path -LiteralPath "$root\out\DAAS.exe")) { throw 'out\DAAS.exe was not built' }

$releaseDir = "$root\out\release"
New-Item -ItemType Directory -Force $releaseDir | Out-Null
$zip = "$releaseDir\DAAS-update.zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -LiteralPath "$root\out\DAAS.exe" -DestinationPath $zip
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
