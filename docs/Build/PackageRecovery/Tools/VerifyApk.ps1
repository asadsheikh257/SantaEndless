param([Parameter(Mandatory=$true)][string]$Apk)
$ErrorActionPreference = 'Stop'
$android = 'C:/Program Files/Unity/Hub/Editor/6000.6.12f1/Editor/Data/PlaybackEngines/AndroidPlayer'
$java = Join-Path $android 'OpenJDK/bin/java.exe'
$sdkTools = Join-Path $android 'SDK/build-tools/36.0.0'
$folder = 'D:/Projects/SheruKiAseiTesi/docs/Build/PackageRecovery'
if (!(Test-Path -LiteralPath $Apk -PathType Leaf)) { throw 'APK does not exist.' }
& $java -jar (Join-Path $sdkTools 'lib/apksigner.jar') verify --verbose --print-certs $Apk > "$folder/ApkSignature.txt"
$signatureExit = $LASTEXITCODE
& (Join-Path $sdkTools 'aapt2.exe') dump badging $Apk > "$folder/ApkBadging.txt"
$badgingExit = $LASTEXITCODE
& (Join-Path $sdkTools 'zipalign.exe') -c -P 16 -v 4 $Apk > "$folder/ApkAlignment.txt"
$alignmentExit = $LASTEXITCODE
if ($signatureExit -ne 0 -or $badgingExit -ne 0 -or $alignmentExit -ne 0) { throw 'APK verification failed. Inspect the three reports.' }
$badging = Get-Content -Raw -LiteralPath "$folder/ApkBadging.txt"
if ($badging -notmatch "package: name='com.DenvzlaEstudio.InfiniteRunnerEngine3D.test'" -or
    $badging -notmatch 'application-debuggable' -or $badging -notmatch "native-code: 'arm64-v8a'") {
    throw 'Unexpected package identity, debug flag or architecture.'
}
$file = Get-Item -LiteralPath $Apk
$result = [pscustomobject]@{
    path=$file.FullName; bytes=$file.Length; MiB=[math]::Round($file.Length/1MB,2)
    sha256=(Get-FileHash -LiteralPath $Apk -Algorithm SHA256).Hash.ToLowerInvariant()
    signatureExit=$signatureExit; badgingExit=$badgingExit; alignmentExit=$alignmentExit; deviceInstalled=$false
}
$result | ConvertTo-Json | Set-Content -LiteralPath "$folder/APK.json"
$result | ConvertTo-Json
