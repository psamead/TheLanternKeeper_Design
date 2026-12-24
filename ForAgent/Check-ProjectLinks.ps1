# Read-only. Run on the workstation whose access you want to check.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$design = '\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design'
$unity = '\\HAOXI-RTX\UnityProject\TheLanternKeeper2D'
$vault = '\\HAOXI-RTX\d\MyObsidian\NoteBookmark'
$notes = "$vault\TheLanternKeeper2D"
$index = "$notes\Knowledge Base Index.md"
$summary = "$notes\The Lantern Keeper 2D Current Handoff.md"
$handoff = "$unity\Docs\PROJECT_HANDOFF.md"
$guide = "$design\ForAgent\NETWORK_HANDOFF.md"
$log = "$design\TechnicalArt\MENU_UNITY_PROGRESS.md"
$resume = "$design\HOME_ART_RESUME.md"
$documents = @{}
function Read-LanternDocument([string]$Path) {
    if (-not $documents.ContainsKey($Path)) {
        $body = Get-Content -LiteralPath $Path -Raw -Encoding UTF8
        if ([string]::IsNullOrWhiteSpace($body)) { throw "Empty record: $Path" }
        $documents[$Path] = $body
    }
    return $documents[$Path]
}
$hub = Read-LanternDocument "$vault\Knowledge Base Home.md"
if (-not $hub.Contains('[[TheLanternKeeper2D/Knowledge Base Index')) { throw 'Missing vault home link' }
$pages = @($index,$summary,$handoff,$guide,$resume,"$design\ForAgent\README.md","$design\ForAgent\Unity\UNITY_AGENTS.md","$unity\AGENTS.md")
$count = 0
foreach ($page in $pages) {
    $text = Read-LanternDocument $page
    foreach ($match in [regex]::Matches($text, '\]\((file://[^)]+)\)')) {
        $uri = [uri]$match.Groups[1].Value
        $path = [IO.Path]::GetFullPath($uri.LocalPath)
        if (-not ($path.StartsWith("$design\",'OrdinalIgnoreCase') -or $path.StartsWith("$unity\",'OrdinalIgnoreCase') -or $path.StartsWith("$notes\",'OrdinalIgnoreCase')) -or $path -notlike '*.md') {
            throw "Unexpected file link in $page -> $path"
        }
        $null = Read-LanternDocument $path
        $count++
    }
}
foreach ($target in @($log,"$design\CommandForAgentToInitialRun\README.md","$design\ForAgent\PORTFOLIO_PRODUCTION_STATUS.md","$design\ForDesignPortfolio\README.md")) {
    if (-not $documents.ContainsKey($target)) { throw "Missing handoff link: $target" }
}
foreach ($pair in @(@($guide,$index),@($guide,$handoff),@($index,$resume),@($index,$handoff),@($handoff,$index),@($handoff,$log),@($handoff,$resume))) {
    $expected = ([uri]$pair[1]).AbsoluteUri
    if ($documents[$pair[0]].IndexOf($expected,[StringComparison]::OrdinalIgnoreCase) -lt 0) { throw "Missing link from $($pair[0]) to $expected" }
}
$wikiCount = 0
foreach ($page in @($index,$summary)) {
    foreach ($match in [regex]::Matches($documents[$page], '\[\[([^\]|#]+)')) {
        $relative = $match.Groups[1].Value.Replace('/','\') + '.md'
        $path = [IO.Path]::GetFullPath((Join-Path $vault $relative))
        if (-not $path.StartsWith("$vault\",'OrdinalIgnoreCase')) { throw "Unexpected wiki link: $path" }
        $null = Read-LanternDocument $path
        $wikiCount++
    }
}
if ($documents["$unity\AGENTS.md"] -cne $documents["$design\ForAgent\Unity\UNITY_AGENTS.md"]) { throw 'Unity agent instructions differ from the design copy' }
if ($env:COMPUTERNAME -eq 'HAOXI-SURFACEP') {
    $legacy = Join-Path $env:USERPROFILE 'Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder'
    if ((Get-Item -LiteralPath $legacy).Target -notcontains $design) { throw "Check legacy link: $legacy" }
    if ((Read-LanternDocument "$legacy\ForAgent\NETWORK_HANDOFF.md") -cne $documents[$guide]) { throw 'Legacy path returned different text' }
}
"PASS $env:COMPUTERNAME $(Get-Date -Format o) | $count file links, $wikiCount wiki links, $($documents.Count) readable paths | read-only"
