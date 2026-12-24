# Run from the design share on the workstation being checked.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$root = '\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design'
$portfolio = Join-Path $root 'ForDesignPortfolio'
$package = Join-Path $portfolio 'Source\TheLanternKeeper_Portfolio_2026-11-15_v1'
foreach ($file in @('AGENTS.md','ForAgent\README.md','ForAgent\NETWORK_HANDOFF.md','ForDesignPortfolio\README.md')) {
    Get-Content -LiteralPath (Join-Path $root $file) -Encoding UTF8 -TotalCount 1 | Out-Null
}
$manifest = Get-Content -LiteralPath (Join-Path $package 'asset_manifest.json') -Encoding UTF8 -Raw | ConvertFrom-Json
if ($manifest.Count -ne 32) { throw 'Unexpected v1 asset count' }
foreach ($asset in $manifest) {
    foreach ($path in @($asset.source, $asset.packaged)) {
        if (-not ([IO.Path]::GetFullPath($path)).StartsWith(($root + '\'), [StringComparison]::OrdinalIgnoreCase)) { throw "Outside design share: $path" }
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $asset.sha256) { throw "Hash mismatch: $path" }
    }
}
$report = Get-Content -LiteralPath (Join-Path $package 'export_validation.json') -Encoding UTF8 -Raw | ConvertFrom-Json
$pdf = Join-Path $portfolio 'TheLanternKeeper_Portfolio_2026-11-15_v1.pdf'
if ($report.pdf -ne $pdf -or (Get-Item -LiteralPath $pdf).Length -ne $report.bytes) { throw "Check PDF: $pdf" }
$files = @((Join-Path $portfolio $report.external_links[0]),(Join-Path $package 'TheLanternKeeper_Portfolio.idml'),(Join-Path $package 'TheLanternKeeper_Portfolio_RTX-linked.idml'),(Join-Path $package 'TheLanternKeeper_Portfolio.designcraft'))
foreach ($path in $files) {
    if (-not ([IO.Path]::GetFullPath($path)).StartsWith(($portfolio + '\'), [StringComparison]::OrdinalIgnoreCase)) { throw "Outside portfolio: $path" }
    $stream = [IO.File]::OpenRead($path)
    try { if ($stream.ReadByte() -lt 0) { throw "Empty file: $path" } } finally { $stream.Dispose() }
}
$probe = Join-Path $portfolio ('.tlk-' + [guid]::NewGuid().ToString('N') + '.tmp')
$test = [IO.File]::Open($probe, [IO.FileMode]::CreateNew, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
try {
    $test.WriteByte(42)
    $test.Flush()
    $test.Position = 0
    if ($test.ReadByte() -ne 42) { throw 'Write test failed' }
} finally {
    $test.Dispose()
    Remove-Item -LiteralPath $probe
}
"PASS $env:COMPUTERNAME $(Get-Date -Format o) | 32 asset pairs, PDF size, media and source access, portfolio read/write | $root"
