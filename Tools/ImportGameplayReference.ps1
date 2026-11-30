$ErrorActionPreference = 'Stop'
$sourceRoot = 'F:/steal_an_eggs-release-0.2.0/steal_an_eggs-release-0.2.0'
$targetRoot = Split-Path $PSScriptRoot -Parent
$guidMap = @{}
Get-ChildItem "$sourceRoot/Assets" -Recurse -Filter *.meta | ForEach-Object {
    $match = [regex]::Match([IO.File]::ReadAllText($_.FullName), '(?m)^guid: ([a-f0-9]+)')
    if ($match.Success) { $guidMap[$match.Groups[1].Value] = $_.FullName.Substring(0, $_.FullName.Length - 5) }
}
function Field($text, $key, $default = '') {
    $match = [regex]::Match($text, '(?m)^\s*' + [regex]::Escape($key) + ':\s*([^\r\n]*)')
    if ($match.Success) { return $match.Groups[1].Value.Trim() }
    return $default
}
$copied = @{}
function Copy-Art($path) {
    if (!$path -or !(Test-Path -LiteralPath $path -PathType Leaf)) { return '' }
    $relative = $path.Substring($sourceRoot.Length + 1).Replace('\','/')
    $destination = Join-Path $targetRoot $relative
    if (!(Test-Path -LiteralPath $destination)) { throw "Original asset missing. Run Tools/CopyOriginalArt.ps1 first: $relative" }
    $copied[$path] = $true
    return $relative
}
$pets = @(); $petGuids = @{}
Get-ChildItem "$sourceRoot/Assets/Game/Data/Pets" -Recurse -Filter *.asset | Sort-Object Name | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $id = Field $text 'id'
    if ($id -like 'halloween_*') { return }
    $guid = Field ([IO.File]::ReadAllText("$($_.FullName).meta")) 'guid'
    $petGuids[$guid] = $id
    $visualGuid = [regex]::Match($text, 'prefabAsset:\s*\r?\n\s*m_AssetGUID: (\w+)').Groups[1].Value
    $eggGuid = [regex]::Match($text, 'eggAsset:\s*\r?\n\s*m_AssetGUID: (\w+)').Groups[1].Value
    $pets += @{
        id=$id; name=(Field $text 'petName'); rarity=[int](Field $text 'rarityType' '0')
        income=[double](Field $text 'income' '1'); hatchSeconds=[float](Field $text 'hatchDuration' '10')
        weight=[float](Field $text 'spawnChance' '1'); cashReward=[double](Field $text 'cashReward' '0')
        speedReward=[double](Field $text 'speedReward' '0')
        visualPath=(Copy-Art $guidMap[$visualGuid]); eggPath=(Copy-Art $guidMap[$eggGuid])
    }
}
$zones = @()
$playableZonePets = @{
    1 = @('pet_config_1', 'pet_config_6')
    2 = @('pet_config_9', 'pet_config_10')
    3 = @('pet_config_17', 'pet_config_19')
}
Get-ChildItem "$sourceRoot/Assets/Game/Data/Zones" -Filter 'ZoneConfig *.asset' | Where-Object { $_.BaseName -ne 'ZoneConfig Halloween' } | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $zoneIndex = [int](Field $text 'index')
    if (!$playableZonePets.ContainsKey($zoneIndex)) { return }
    $members = @()
    foreach ($match in [regex]::Matches($text, 'guid: ([a-f0-9]{32})')) {
        $petId = $petGuids[$match.Groups[1].Value]
        if ($petId -in $playableZonePets[$zoneIndex]) { $members += $petId }
    }
    if ($members.Count -ne 2) { throw "Expected two playable pets in zone $zoneIndex." }
    $zones += @{ index=[int](Field $text 'index'); name=(Field $text 'zoneName'); requiredSpeed=[double](Field $text 'speedPointRequired'); guardPower=[double](Field $text 'speedPointGuardian'); hitDistance=[float](Field $text 'guardHitDistance'); hitForce=[float](Field $text 'guardHitForce'); boostRange=[float](Field $text 'guardBoostRange'); followRange=[float](Field $text 'guardFollowRange'); sprintRange=[float](Field $text 'guardSprintRange'); grace=[float](Field $text 'guardTimeDelayChase'); petIds=$members; incomeBonus=[float](Field $text 'permanentIncomePercent' '5') }
}
$tiers = @()
Get-ChildItem "$sourceRoot/Assets/Game/Data/EggTiers" -Filter *.asset | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $tiers += @{ tier=[int](Field $text 'tier'); name=(Field $text 'tierName'); weight=[float](Field $text 'ratio'); incomeMultiplier=[float](Field $text 'petIncomeMultiple'); eggScale=[float](Field $text 'eggScale'); petScale=[float](Field $text 'petScale'); hatchMultiplier=[float](Field $text 'hatchDurationMultiple'); carryPenalty=[float](Field $text 'carrySpeedPenalty') }
}
$speed = @()
$text = [IO.File]::ReadAllText("$sourceRoot/Assets/Game/Resources/SpeedLevelConfig.asset")
foreach ($m in [regex]::Matches($text, 'totalXp: ([\d.]+)\s+actualSpeed: ([\d.]+)')) { $speed += @{ power=[double]$m.Groups[1].Value; speed=[float]$m.Groups[2].Value } }
$treadmills = @()
$text = [IO.File]::ReadAllText("$sourceRoot/Assets/Game/Resources/TreadmillDatabase.asset")
foreach ($m in [regex]::Matches($text, '(?ms)  - level: .*?(?=  - level:|  stepInterval:|\z)')) {
    $refGuid = [regex]::Match($m.Value, 'prefab:.*guid: (\w+)').Groups[1].Value
    $treadmills += @{ level=[int](Field $m.Value '- level'); cost=[double](Field $m.Value 'cost'); gain=[double](Field $m.Value 'speedPerStep'); visualPath=(Copy-Art $guidMap[$refGuid]) }
}
$bases = @()
Get-ChildItem "$sourceRoot/Assets/Game/Data/Bases" -Filter *.asset | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $bases += @{ level=[int](Field $text 'id'); cost=[double](Field $text 'price'); capacity=[int](Field $text 'petCapacity') }
}
$shop = @()
foreach ($kind in @('Skin','Trails')) {
    Get-ChildItem "$sourceRoot/Assets/Game/Data/$kind" -Filter *.asset | ForEach-Object {
        $text = [IO.File]::ReadAllText($_.FullName)
        $id = Field $text 'id'
        if ($id -eq 'skin_halloween') { return }
        $refKey = if ($kind -eq 'Skin') { 'prefab' } else { 'vfxPrefab' }
        $refGuid = [regex]::Match($text, $refKey + ':.*guid: (\w+)').Groups[1].Value
        $price = [regex]::Match($text, 'cash:\s*amount: ([\d.]+)').Groups[1].Value
        $multiplier = if ($kind -eq 'Skin') { 1 + [float](Field $text 'treadmillSpeedBonusPercent' '0') / 100 } else { [float](Field $text 'speedMultiplier' '1') }
        $shop += @{ id=$id; name=(Field $text 'displayName' $_.BaseName); kind=$kind; cost=[double]$price; multiplier=$multiplier; visualPath=(Copy-Art $guidMap[$refGuid]) }
    }
}
$daily = @(); $text = [IO.File]::ReadAllText("$sourceRoot/Assets/Game/Data/DailyRewardConfig.asset")
foreach ($m in [regex]::Matches($text, '(?ms)  - type: .*?(?=  - type:|\z)')) {
    if ((Field $m.Value '- type') -eq '2') { continue }
    $petGuid = [regex]::Match($m.Value, 'pet:.*guid: (\w+)').Groups[1].Value
    $tierGuid = [regex]::Match($m.Value, 'tier:.*guid: (\w+)').Groups[1].Value
    $tier = if ($guidMap[$tierGuid]) { [int](Field ([IO.File]::ReadAllText($guidMap[$tierGuid])) 'tier' '1') } else { 1 }
    $daily += @{ type=[int](Field $m.Value '- type'); amount=[double](Field $m.Value 'amount'); multiplier=((Field $m.Value 'useMultiplier') -eq '1'); petId=$petGuids[$petGuid]; tier=$tier }
}
$data = @{ pets=$pets; zones=@($zones | Sort-Object { $_['index'] }); tiers=@($tiers | Sort-Object { $_['tier'] }); speeds=$speed; treadmills=$treadmills; bases=@($bases | Sort-Object { $_['level'] }); shop=$shop; daily=$daily
    playerPath=(Copy-Art "$sourceRoot/Assets/Game/Prefabs/Characters/Character_Skin_01_Demo.prefab")
    treadmillPath=(Copy-Art "$sourceRoot/Assets/Game/Prefabs/Original/Treadmill_1.prefab")
    nestPath=(Copy-Art "$sourceRoot/Assets/Game/Prefabs/Environment/EggNest.prefab")
}
New-Item -ItemType Directory -Force "$targetRoot/Assets/01 RESOURCES/Gameplay" | Out-Null
$data | ConvertTo-Json -Depth 8 | Set-Content -Encoding UTF8 "$targetRoot/Assets/01 RESOURCES/Gameplay/SourceBalance.json"
Write-Output "Imported $($pets.Count) pets, $($zones.Count) zones, $($tiers.Count) tiers and $($copied.Count) art assets."
