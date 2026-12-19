$ErrorActionPreference = 'Stop'
$repo = 'D:/Projects/SheruKiAseiTesi'
$unityCli = "$env:LOCALAPPDATA/Unity/bin/unity.exe"
$packages = @(
    'com.unity.ai.inference',
    'com.unity.ai.navigation',
    'com.unity.collab-proxy',
    'com.unity.ide.rider',
    'com.unity.learn.iet-framework',
    'com.unity.microsoft.gdk',
    'com.unity.microsoft.gdk.tools',
    'com.unity.multiplayer.center',
    'com.unity.timeline',
    'com.unity.visualscripting'
)
$results = [System.Collections.Generic.List[object]]::new()
function Wait-Ready {
    $deadline = (Get-Date).AddMinutes(8)
    do {
        $stateText = & $unityCli command --project-path $repo --caller plugin --skill unity-pipeline editor status --format json 2>$null
        try { $state = $stateText | ConvertFrom-Json } catch { $state = $null }
        if ($state.status -eq 'ready' -and !$state.compiling -and !$state.domainReloadInProgress) { return }
        if ((Get-Date) -gt $deadline) { throw 'Editor readiness timed out; do not continue removing packages.' }
        Start-Sleep -Seconds 2
    } while ($true)
}
foreach ($package in $packages) {
    Wait-Ready
    $manifest = Get-Content -Raw -LiteralPath "$repo/Packages/manifest.json" | ConvertFrom-Json
    if ($null -eq $manifest.dependencies.PSObject.Properties[$package]) {
        throw "$package is already absent; inspect before applying the removal again."
    }
    $responseText = & $unityCli command --project-path $repo --caller plugin --skill unity-pipeline package remove --format json -- --name $package --confirm true --dry-run false
    $response = $responseText | ConvertFrom-Json
    if (!$response.applied -or $response.status -ne 'in_progress') { throw "Package removal was not accepted for $package" }
    $deadline = (Get-Date).AddMinutes(8)
    do {
        Start-Sleep -Seconds 2
        $manifest = Get-Content -Raw -LiteralPath "$repo/Packages/manifest.json" | ConvertFrom-Json
        if ($null -eq $manifest.dependencies.PSObject.Properties[$package]) { break }
        if ((Get-Date) -gt $deadline) { throw "Package removal timed out for $package" }
    } while ($true)
    Wait-Ready
    $status = & $unityCli command --project-path $repo --caller plugin --skill unity-pipeline package status --format json | ConvertFrom-Json
    if ($status.argument -ne $package -or $status.status -ne 'completed' -or !$status.success) {
        throw "Native Package Manager did not verify $package removal"
    }
    $results.Add([pscustomobject]@{package=$package;nativeStatus=$status.status;success=$status.success;completedAt=$status.completedAt})
    $results | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$repo/docs/Build/PackageRecovery/PackageCleanupOperations.json"
    Write-Output "Removed and verified $package"
}
