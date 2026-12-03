param(
    [string]$Version = '0.1.0',
    [switch]$SkipInstaller
)
$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $Root 'src\XLV\XLV.csproj'
$Bundle = Join-Path $Root 'tools\scrcpy-bundle.zip'
$Publish = Join-Path $Root 'artifacts\publish'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET 8 SDK is required. Install the .NET 8 SDK on Windows x64.'
}
if (-not (Test-Path $Bundle)) {
    throw "Bundled tools archive not found: $Bundle"
}
if (Test-Path $Publish) { Remove-Item $Publish -Recurse -Force }
New-Item -ItemType Directory -Force -Path $Publish | Out-Null

Write-Host "Publishing XLV $Version for Windows x64..."
dotnet publish $Project -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true `
    -p:Version=$Version -p:AssemblyVersion=$Version.0 `
    -p:FileVersion=$Version.0 -o $Publish
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }
$Exe = Join-Path $Publish 'XLV.exe'
if (-not (Test-Path $Exe)) { throw 'Publish did not produce XLV.exe.' }
Write-Host ("XLV.exe size: {0:N1} MB" -f ((Get-Item $Exe).Length / 1MB))

if (-not $SkipInstaller) {
    $Iscc = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($Iscc) {
        & $Iscc.Source "/DMyAppVersion=$Version" (Join-Path $Root 'installer\XLV.iss')
        if ($LASTEXITCODE -ne 0) { throw 'Inno Setup compilation failed.' }
        Write-Host 'Installer and matching Inno Setup uninstaller generated.'
    } else {
        Write-Warning 'ISCC.exe (Inno Setup 6) not found. XLV.exe is published; installer remains source-only.'
    }
}
Write-Host "Release files are in $Root\artifacts"
