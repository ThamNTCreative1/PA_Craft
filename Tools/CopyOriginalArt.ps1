$ErrorActionPreference = 'Stop'
$sourceRoot = 'F:/steal_an_eggs-release-0.2.0/steal_an_eggs-release-0.2.0'
$targetRoot = [IO.Path]::GetFullPath((Split-Path $PSScriptRoot -Parent))
$backupRoot = Join-Path $targetRoot ('Artifacts/PreviousReferenceArt-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
$oldArt = [IO.Path]::GetFullPath((Join-Path $targetRoot 'Assets/ReferenceArt'))
if (!$oldArt.StartsWith($targetRoot + [IO.Path]::DirectorySeparatorChar) -or !$backupRoot.StartsWith($targetRoot)) { throw 'Backup path outside workspace' }
if (Test-Path -LiteralPath $oldArt) {
    New-Item -ItemType Directory -Force $backupRoot | Out-Null
    Move-Item -LiteralPath $oldArt -Destination (Join-Path $backupRoot 'ReferenceArt')
    if (Test-Path -LiteralPath "$oldArt.meta") { Move-Item -LiteralPath "$oldArt.meta" -Destination (Join-Path $backupRoot 'ReferenceArt.meta') }
}
$extensions = @('.prefab','.unity','.asset','.mat','.fbx','.obj','.mtl','.png','.jpg','.jpeg','.tga','.psd','.tif','.tiff','.exr','.hdr','.bmp','.gif','.anim','.controller','.overridecontroller','.mask','.shader','.shadergraph','.shadersubgraph','.hlsl','.cginc','.compute','.ttf','.otf','.wav','.mp3','.ogg','.aif','.aiff','.mp4','.bytes','.json','.atlas','.skel','.uxml','.uss','.rendertexture','.physicmaterial','.physicsmaterial2d','.flare','.spriteatlas','.guiskin')
$excluded = @('Firebase','GeneratedLocalRepo','GoogleMobileAds','MaxSdk','ExternalDependencyManager','MobileDependencyResolver','AdvertisingExtensions','AddressableAssetsData','BuildMetrics')
$manifest = New-Object System.Collections.Generic.List[object]
Get-ChildItem "$sourceRoot/Assets" -File -Recurse | Where-Object {
    $relative = $_.FullName.Substring($sourceRoot.Length + 8).Replace('\','/')
    $extensions -contains $_.Extension.ToLower() -and $relative.Split('/')[0] -notin $excluded -and $relative -notmatch '^(Game/Scripts|HAVIGAME/Runtime/Plugins)/'
} | ForEach-Object {
    $relative = $_.FullName.Substring($sourceRoot.Length + 1).Replace('\','/')
    $destination = Join-Path $targetRoot $relative
    if (Test-Path -LiteralPath $destination) {
        if ((Get-FileHash -LiteralPath $destination).Hash -ne (Get-FileHash -LiteralPath $_.FullName).Hash) {
            $conflictBackup = Join-Path $backupRoot $relative
            New-Item -ItemType Directory -Force (Split-Path $conflictBackup -Parent) | Out-Null
            Move-Item -LiteralPath $destination -Destination $conflictBackup
            if (Test-Path -LiteralPath "$destination.meta") { Move-Item -LiteralPath "$destination.meta" -Destination "$conflictBackup.meta" }
            Copy-Item -LiteralPath $_.FullName -Destination $destination
            if (Test-Path -LiteralPath "$($_.FullName).meta") { Copy-Item -LiteralPath "$($_.FullName).meta" -Destination "$destination.meta" }
        }
    } else {
        New-Item -ItemType Directory -Force (Split-Path $destination -Parent) | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $destination
        if (Test-Path -LiteralPath "$($_.FullName).meta") { Copy-Item -LiteralPath "$($_.FullName).meta" -Destination "$destination.meta" }
    }
    $hash = (Get-FileHash -LiteralPath $_.FullName).Hash
    if ((Get-FileHash -LiteralPath $destination).Hash -ne $hash) { throw "Copy verification failed: $relative" }
    $manifest.Add([PSCustomObject]@{path=$relative; bytes=$_.Length; sha256=$hash})
}
# Keep folder GUIDs as well as every individual asset GUID.
Get-ChildItem "$sourceRoot/Assets" -Directory -Recurse | ForEach-Object {
    $relative = $_.FullName.Substring($sourceRoot.Length + 1)
    $destination = Join-Path $targetRoot $relative
    if ((Test-Path -LiteralPath $destination) -and (Test-Path -LiteralPath "$($_.FullName).meta") -and !(Test-Path -LiteralPath "$destination.meta")) {
        Copy-Item -LiteralPath "$($_.FullName).meta" -Destination "$destination.meta"
    }
}
New-Item -ItemType Directory -Force "$targetRoot/Artifacts" | Out-Null
$manifest | ConvertTo-Json -Depth 3 | Set-Content -Encoding UTF8 "$targetRoot/Artifacts/OriginalAssetManifest.json"
$balance = Join-Path $targetRoot 'Assets/01 RESOURCES/Gameplay/SourceBalance.json'
$text = [IO.File]::ReadAllText($balance).Replace('Assets/ReferenceArt/', 'Assets/')
[IO.File]::WriteAllText($balance, $text)
Write-Output "Copied and SHA256 verified $($manifest.Count) original assets, plus their .meta files. Previous adapted art backed up at $backupRoot"
