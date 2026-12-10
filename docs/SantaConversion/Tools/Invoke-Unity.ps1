param([Parameter(Mandatory=$true)][string]$Name,[Parameter(Mandatory=$true)][string[]]$UnityArgs)
$ErrorActionPreference='Stop'
$evidence=Join-Path (Split-Path -Parent $PSScriptRoot) 'Evidence'
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
$result=& 'C:\Users\Free Soul\AppData\Local\Unity\bin\unity.exe' command --project-path 'D:/Projects/SheruKiAseiTesi' --caller plugin --skill unity-pipeline --format json @UnityArgs 2>&1
$code=$LASTEXITCODE
$result | Set-Content -LiteralPath (Join-Path $evidence ($Name+'.json')) -Encoding utf8
@{utc=[DateTime]::UtcNow.ToString('o');exitCode=$code;arguments=$UnityArgs} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $evidence ($Name+'.command.json')) -Encoding utf8
$result
exit $code
