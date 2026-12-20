# Lets two agents share this folder: Unity and Git are used by one at a time.
#   pwsh Tools/agent.ps1 compile
#   pwsh Tools/agent.ps1 test
#   pwsh Tools/agent.ps1 build  core|world
#   pwsh Tools/agent.ps1 player core              (Windows build into Builds/)
#   pwsh Tools/agent.ps1 eval   core|world script.cs
#   pwsh Tools/agent.ps1 commit core|world "message" path [path...]
param(
    [Parameter(Mandatory)][ValidateSet('compile', 'test', 'build', 'player', 'eval', 'commit')][string]$Action,
    [string]$Lane,
    [string]$Message,   # commit message, or the .cs file for eval
    [Parameter(ValueFromRemainingArguments)][string[]]$Paths
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
Set-Location $root

# Everything else under the repository belongs to the Core lane.
$worldPaths = '^(Assets/_Project/(Scripts/(Guard|World|Audio)|Editor/World|Tests/(EditMode|PlayMode)/World|Art/World|Prefabs/(Environments|Guard))(/|\.meta$)|docs/lanes/world\.md$)'

function Lock($name) {
    $null = New-Item -ItemType Directory Logs -Force
    $file = "$root/Logs/$name.lock"
    $giveUp = (Get-Date).AddMinutes(15)
    while ($true) {
        try { [IO.File]::Open($file, 'CreateNew').Close(); return $file } catch [IO.IOException] { }
        $held = Get-Item $file -ErrorAction Ignore
        # A crashed run must not block the other agent for ever.
        if ($held -and ((Get-Date) - $held.LastWriteTime).TotalMinutes -gt 10) { Remove-Item $file -ErrorAction Ignore; continue }
        if ((Get-Date) -gt $giveUp) { throw "Gave up waiting for $file" }
        Start-Sleep 2
    }
}

function Unity([string[]]$argv) {
    $portFile = 'Library/Pipeline/.unity-pipeline-port'
    if (-not (Test-Path $portFile)) { throw 'Unity is not open on this folder. Open it in Unity Hub and retry.' }
    $editor = Get-Content $portFile -Raw | ConvertFrom-Json
    Invoke-RestMethod "http://127.0.0.1:$($editor.port)/api/exec" -Method Post -ContentType 'application/json' `
        -Headers @{ Authorization = "Bearer $($editor.evalToken)" } -TimeoutSec 70 -SkipHttpErrorCheck `
        -Body (@{ argv = $argv; timeout = 60000 } | ConvertTo-Json)
}

# The API drops out while Unity reloads scripts, so a failed poll just means "ask again".
function Wait-Unity([string[]]$argv, [scriptblock]$done) {
    $giveUp = (Get-Date).AddMinutes(8)
    while ((Get-Date) -lt $giveUp) {
        Start-Sleep -Milliseconds 1500
        try { $result = (Unity $argv).result } catch { continue }
        if ($result -and (& $done $result)) { return $result }
    }
    throw "Unity did not finish: $argv"
}

function Compile {
    $null = Unity 'script', 'recompile'
    $state = Wait-Unity 'script', 'recompile_status' { param($r) $r.status -notin 'triggered', 'compiling', 'reloading' }
    # A background editor can miss a changed file and report "up_to_date", and tests would then run old code.
    $built = (Get-ChildItem Library/ScriptAssemblies -Filter *.dll | Measure-Object LastWriteTime -Maximum).Maximum
    $missed = @(Get-ChildItem Assets -Recurse -Filter *.cs | Where-Object LastWriteTime -gt $built)
    if ($state.status -eq 'up_to_date' -and $missed) {
        $imports = $missed | ForEach-Object {
            $path = [IO.Path]::GetRelativePath($root, $_.FullName).Replace('\', '/')
            "UnityEditor.AssetDatabase.ImportAsset(`"$path`", UnityEditor.ImportAssetOptions.ForceUpdate);"
        }
        $force = "$imports UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation(); return true;"
        $null = Unity 'script', 'eval', '--code', $force
        Start-Sleep 5
        $state = Wait-Unity 'script', 'recompile_status' { param($r) $r.status -notin 'triggered', 'compiling', 'reloading' }
        'compile: a changed script had been missed, recompiled'
    }
    "compile: status=$($state.status) failed=$($state.compilationFailed)"
    if ($state.compilationFailed) { $state.errors | Out-String; throw 'Compile errors (see the paths above).' }
}

function Test($mode) {
    $previous = (Unity 'test', 'status').result.id
    $started = Unity 'test', 'run', '--mode', $mode, '--async-tests', 'true'
    if (-not $started.success) { throw "Could not start $mode tests: $($started | ConvertTo-Json -Depth 5)" }
    $run = Wait-Unity 'test', 'status' { param($r) $r.id -ne $previous -and $r.status -notmatch 'running|starting|pending|in_progress|queued' }
    "$mode tests: $($run.summary.passed)/$($run.summary.total) passed"
    $run.results | Where-Object status -ne 'Passed' | ForEach-Object { "  $($_.status): $($_.fullName) $($_.message)" }
    if ($run.summary.failed -or -not $run.summary.total) { $script:failed = $true }
}

if ($Action -ne 'compile' -and $Action -ne 'test' -and $Lane -notin 'core', 'world') { throw 'Give the lane: core or world.' }

if ($Action -eq 'commit') {
    if (-not $Message -or -not $Paths) { throw 'Give a message and at least one path.' }
    if ($Message -match 'co-authored-by|generated (with|by)') { throw 'No AI trailers or signatures.' }
    if ((git config user.email) -ne '172918525+AdeelAsghar11@users.noreply.github.com') { throw 'Wrong git identity, see AGENTS.md.' }
    $wanted = foreach ($path in $Paths) {
        $path
        $meta = "$($path.TrimEnd('/', '\')).meta"
        if ((Test-Path $meta) -or (git ls-files -- $meta)) { $meta }
    }
    $lock = Lock git
    try {
        git add -A -- $wanted
        if ($LASTEXITCODE) { throw 'git add failed.' }
        $files = @(git diff --cached --name-only --no-renames -- $wanted)
        if (-not $files) { throw 'Nothing to commit in those paths.' }
        $foreign = @($files | Where-Object { ($_ -match $worldPaths) -ne ($Lane -eq 'world') })
        if ($foreign) { git reset -q -- $foreign; throw "Not your lane, nothing committed:`n$($foreign -join "`n")" }
        # Only these files, whatever the other agent may have staged.
        $files | git commit -q -m $Message --pathspec-from-file=-
        if ($LASTEXITCODE) { throw 'git commit failed.' }
        git push -q
        if ($LASTEXITCODE) {
            git pull --no-rebase --no-edit -q
            if ($LASTEXITCODE) { throw 'Committed locally, but merging the remote failed. Tell the owner.' }
            git push -q
        }
        $remote = (git ls-remote origin refs/heads/main) -split '\s' | Select-Object -First 1
        if ($remote -ne (git rev-parse HEAD)) { throw 'Committed locally, but the push did not land. Tell the owner.' }
        "pushed $remote ($($files.Count) files)"
    }
    finally { Remove-Item $lock -ErrorAction Ignore }
    return
}

$lock = Lock unity
try {
    Compile
    if ($Action -eq 'test') {
        Test editor
        Test playmode
        if ($script:failed) { throw 'Tests failed.' }
    }
    if ($Action -eq 'build') {
        $menu = if ($Lane -eq 'core') { 'Campus Lockdown/Rebuild All' } else { 'Campus Lockdown/Build World' }
        $built = Unity 'script', 'eval', '--code', "return UnityEditor.EditorApplication.ExecuteMenuItem(`"$menu`");"
        if (-not $built.success -or -not $built.result) { throw "Build failed or menu missing: $menu" }
        "built: $menu"
    }
    if ($Action -eq 'player') {
        $report = 'Logs/build.txt'
        Remove-Item $report -ErrorAction Ignore
        # Queued, because a build takes longer than one request may. On the update tick, because delayCall can
        # wait for ever in a background editor. A script reload drops the queue, so ask again if the build never
        # reports that it started.
        $queue = 'UnityEditor.EditorApplication.CallbackFunction run = null; run = () => { UnityEditor.EditorApplication.update -= run; UnityEditor.EditorApplication.ExecuteMenuItem("Campus Lockdown/Build Windows"); }; UnityEditor.EditorApplication.update += run; return true;'
        $giveUp = (Get-Date).AddMinutes(30)
        $asked = 0
        $askAgain = Get-Date
        while ($true) {
            $result = if (Test-Path $report) { Get-Content $report -Raw }
            if ($result -and $result -ne 'Running') { break }
            if (-not $result -and (Get-Date) -ge $askAgain) {
                if ($asked++ -ge 3) { throw 'The build never started.' }
                try { $null = Unity 'script', 'eval', '--code', $queue } catch { }
                $askAgain = (Get-Date).AddSeconds(90)
            }
            if ((Get-Date) -gt $giveUp) { throw 'The build did not finish in 30 minutes.' }
            (Get-Item $lock).LastWriteTime = Get-Date   # still ours, however long it takes
            Start-Sleep 5
        }
        "player: $result"
        if ($result -notlike 'Succeeded*') { throw 'The player build failed.' }
    }
    if ($Action -eq 'eval') {
        Unity 'script', 'eval', '--file', (Resolve-Path $Message).Path | ConvertTo-Json -Depth 8
    }
}
finally { Remove-Item $lock -ErrorAction Ignore }
