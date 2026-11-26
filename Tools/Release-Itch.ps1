[CmdletBinding()]
param(
    [ValidatePattern('^[^/\s]+/[^/\s]+$')]
    [string]$ItchTarget = 'horseman7/shardline',

    [string]$UnityPath = 'D:\6000.3.26f1\Editor\Unity.exe',

    [switch]$BuildOnly
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$projectSettingsPath = Join-Path $projectRoot 'ProjectSettings\ProjectSettings.asset'
$buildLogPath = Join-Path $projectRoot 'Logs\AndroidReleaseBuild.log'

if (-not (Test-Path -LiteralPath $UnityPath)) {
    throw "Unity Editor was not found at '$UnityPath'. Pass its path with -UnityPath."
}

$versionLine = Select-String -LiteralPath $projectSettingsPath -Pattern '^  bundleVersion: (.+)$'
if (-not $versionLine) {
    throw 'Could not read bundleVersion from ProjectSettings.asset.'
}

$version = $versionLine.Matches[0].Groups[1].Value.Trim()
$buildDirectory = Join-Path $projectRoot 'Builds\Android'
$apkPath = Join-Path $buildDirectory "Shardline-$version.apk"

New-Item -ItemType Directory -Force -Path $buildDirectory | Out-Null
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $buildLogPath) | Out-Null

$env:SHARDLINE_BUILD_PATH = $apkPath

Write-Host "Building Shardline $version for Android..."
$unityArguments = @(
    '-batchmode',
    '-quit',
    '-projectPath', $projectRoot,
    '-buildTarget', 'Android',
    '-executeMethod', 'Shardline.Editor.ShardlineAndroidBuild.BuildAndroid',
    '-logFile', $buildLogPath
)

$unityProcess = Start-Process `
    -FilePath $UnityPath `
    -ArgumentList $unityArguments `
    -Wait `
    -PassThru `
    -NoNewWindow

if ($unityProcess.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $apkPath)) {
    throw "Unity build failed. See '$buildLogPath'."
}

Write-Host "APK created: $apkPath"

if ($BuildOnly) {
    Write-Host 'Upload skipped because -BuildOnly was supplied.'
    exit 0
}

$butler = Get-Command butler -ErrorAction SilentlyContinue
if (-not $butler) {
    throw 'butler is not available on PATH. Install it or add C:\Butler to PATH.'
}

Write-Host "Uploading to ${ItchTarget}:android..."
& $butler.Source push $apkPath "${ItchTarget}:android" --userversion $version

if ($LASTEXITCODE -ne 0) {
    throw 'butler upload failed. Run `butler login` once, then try again.'
}

Write-Host "Published Shardline $version to https://$($ItchTarget.Replace('/', '.itch.io/'))"
