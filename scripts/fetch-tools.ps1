# Downloads the latest official scrcpy (Windows x64) release into tools/scrcpy
# and packs it as tools/scrcpy-bundle.zip, which gets embedded into XLV.exe
$ErrorActionPreference = 'Stop'
$dest = Join-Path $PSScriptRoot '..\tools\scrcpy'
$tmp  = Join-Path ([IO.Path]::GetTempPath()) ("scrcpy-" + [guid]::NewGuid())
New-Item -ItemType Directory -Force -Path $dest, $tmp | Out-Null

$headers = @{ 'User-Agent' = 'XLV' }
if ($env:GITHUB_TOKEN) { $headers['Authorization'] = "Bearer $env:GITHUB_TOKEN" }
$rel   = Invoke-RestMethod 'https://api.github.com/repos/Genymobile/scrcpy/releases/latest' -Headers $headers
$asset = $rel.assets | Where-Object { $_.name -match '^scrcpy-win64-.*\.zip$' } | Select-Object -First 1
if (-not $asset) { throw 'No scrcpy-win64 asset found in latest release.' }

$zip = Join-Path $tmp $asset.name
Write-Host "Downloading $($asset.name) ..."
Invoke-WebRequest $asset.browser_download_url -OutFile $zip
Expand-Archive $zip -DestinationPath $tmp -Force
$inner = Get-ChildItem $tmp -Directory | Select-Object -First 1
Copy-Item (Join-Path $inner.FullName '*') $dest -Recurse -Force
Remove-Item $tmp -Recurse -Force

$bundle = Join-Path $PSScriptRoot '..\tools\scrcpy-bundle.zip'
if (Test-Path $bundle) { Remove-Item $bundle -Force }
Compress-Archive -Path (Join-Path $dest '*') -DestinationPath $bundle -CompressionLevel Optimal
Write-Host "scrcpy $($rel.tag_name) ready in $dest"
