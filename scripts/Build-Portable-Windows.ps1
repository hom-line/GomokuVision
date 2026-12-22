[CmdletBinding()]
param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'csharp/GomokuVision.Desktop/GomokuVision.Desktop.csproj'
$out = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $out) { throw 'Output directory must not already exist.' }
$work = Join-Path ([IO.Path]::GetTempPath()) ('gv-build-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
try {
    & python (Join-Path $root 'python/tools/restore_demo_videos.py') --verify
    if ($LASTEXITCODE -ne 0) { throw 'Demo verification failed.' }
    & dotnet --version
    & dotnet restore $project -r win-x64 -p:SelfContained=true -p:PublishSingleFile=true -p:PortableBuild=true
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
    $notices = Join-Path $work 'notices'
    New-Item -ItemType Directory -Path $notices | Out-Null
    $assets = Get-Content (Join-Path (Split-Path $project -Parent) 'obj/project.assets.json') -Raw | ConvertFrom-Json
    foreach ($lib in $assets.libraries.PSObject.Properties) {
        if ($lib.Value.type -ne 'package') { continue }
        $packagePath = $lib.Value.path
        foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
            $pkg = Join-Path $folder $packagePath
            if (-not (Test-Path $pkg)) { continue }
            $dest = Join-Path $notices ($lib.Name -replace '[^a-zA-Z0-9._-]', '_')
            foreach ($file in @(Get-ChildItem -Path $pkg -Recurse -File | Where-Object {$_.Name -match '(?i)^(license|licence|third.?party.?notices?|notice)([._-].*)?$'})) {
                $relative = [IO.Path]::GetRelativePath($pkg,$file.FullName)
                $target = Join-Path $dest $relative
                New-Item -ItemType Directory -Force -Path (Split-Path $target -Parent) | Out-Null
                Copy-Item -LiteralPath $file.FullName -Destination $target
            }
            break
        }
    }
    $pub = Join-Path $work 'publish'
    & dotnet publish $project -c Release -r win-x64 --self-contained true --no-restore -o $pub -p:PortableBuild=true "-p:PortableNoticesDir=$notices" -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -p:Version=0.4.0-preview
    if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
    $files = @(Get-ChildItem $pub -Recurse -File)
    if ($files.Count -ne 1 -or $files[0].Name -ne 'GomokuVision.Desktop.exe') { throw ('Expected single EXE; found: ' + ($files.Name -join ', ')) }
    New-Item -ItemType Directory -Path $out | Out-Null
    $exe = Join-Path $out 'GomokuVision.exe'
    Copy-Item -LiteralPath $files[0].FullName -Destination $exe
    $testDir = Join-Path $work 'standalone test'
    New-Item -ItemType Directory -Path $testDir | Out-Null
    Copy-Item $exe $testDir
    $report = Join-Path $testDir 'smoke.json'
    $oldPath = $env:PATH
    try {
        $env:PATH = "$env:SystemRoot\System32;$env:SystemRoot"
        $proc = Start-Process -FilePath (Join-Path $testDir 'GomokuVision.exe') -ArgumentList ('--portable-self-test "' + $report + '"') -WorkingDirectory $testDir -PassThru
        if (-not $proc.WaitForExit(180000)) { if(Test-Path $report){Get-Content $report}; $proc.Kill(); throw 'Portable self-test timed out.' }
        if ($proc.ExitCode -ne 0) { if(Test-Path $report){Get-Content $report}; throw ('Portable test exit ' + $proc.ExitCode) }
    } finally { $env:PATH = $oldPath }
    $json = Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
    if ($json.status -ne 'PASS' -or $json.moves -ne 41 -or $json.frames_read -ne 961) { throw 'Portable smoke evidence failed.' }
    Copy-Item $report (Join-Path $out 'portable-selftest.json')
    $digest = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
    "$digest  GomokuVision.exe" | Set-Content -LiteralPath (Join-Path $out 'SHA256.txt') -Encoding ascii
    Write-Host "PORTABLE_PASS: $digest"
    Get-Content $report
} finally {
    Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue
}
