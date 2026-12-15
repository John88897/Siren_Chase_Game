# Removes leftover Git conflict blocks (<<<<<<< ... >>>>>>>) from a Unity scene.
# It only removes a block when everything inside it is empty / blank lines.
# If a block contains real content, it stops and changes nothing.
#
# Run from the project folder (the one that contains Assets):
#   powershell -ExecutionPolicy Bypass -File fix_conflicts.ps1
# Another file:
#   powershell -ExecutionPolicy Bypass -File fix_conflicts.ps1 -Path "Assets\Scenes\Other.unity"
param(
    [string]$Path = "Assets\Scenes\ResultScreen.unity"
)

if (-not (Test-Path $Path)) {
    Write-Host "File not found: $Path"
    Write-Host "Run this from the project folder (the one that contains Assets)."
    exit 1
}

$full = (Resolve-Path $Path).Path
$lines = [System.IO.File]::ReadAllLines($full)

$out = New-Object System.Collections.Generic.List[string]
$inConflict = $false
$blocks = 0
$unsafe = $false

foreach ($line in $lines) {
    if ($line.StartsWith("<<<<<<<")) { $inConflict = $true; $blocks++; continue }
    if ($line.StartsWith(">>>>>>>")) { $inConflict = $false; continue }

    if ($inConflict) {
        if ($line.StartsWith("=======")) { continue }
        if ($line.Trim() -ne "") { $unsafe = $true }   # real content inside a block
        continue
    }

    $out.Add($line)
}

if ($blocks -eq 0) {
    Write-Host "No conflict markers found in $Path. Nothing to do."
    exit 0
}

if ($unsafe) {
    Write-Host "STOP: a conflict block contains real content, so nothing was changed."
    Write-Host "Send the file (or the lines around the markers) and it can be fixed by hand."
    exit 1
}

# backup outside the project so Unity does not import it
$backup = Join-Path $env:TEMP ("scene-backup-" + (Get-Date -Format "yyyyMMdd-HHmmss") + ".unity")
Copy-Item $full $backup -Force

$text = ($out -join "`n") + "`n"
[System.IO.File]::WriteAllText($full, $text, (New-Object System.Text.UTF8Encoding($false)))

$left = (Select-String -Path $full -Pattern "^(<<<<<<<|=======|>>>>>>>)" | Measure-Object).Count
Write-Host "Removed $blocks conflict block(s). Markers left: $left"
Write-Host "Backup of the old file: $backup"
