param([Parameter(Mandatory=$true)][string]$Name,[Parameter(Mandatory=$true)][string[]]$UnityArgs)
$ErrorActionPreference='Stop'
$evidence=Join-Path (Split-Path -Parent $PSScriptRoot) 'Evidence'
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
$sourceHash=$null
$fileIndex=[Array]::IndexOf($UnityArgs,'--file')
if($fileIndex -ge 0 -and $fileIndex+1 -lt $UnityArgs.Length){
    $sourcePath=$UnityArgs[$fileIndex+1]
    if(Test-Path -LiteralPath $sourcePath){$sourceHash=(Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash.ToLowerInvariant()}
}
$result=& 'C:/Users/Free Soul/AppData/Local/Unity/bin/unity.exe' command --project-path 'D:/Projects/SheruKiAseiTesi' --caller plugin --skill unity-pipeline --format json @UnityArgs 2>&1
$code=$LASTEXITCODE
$raw=($result | ForEach-Object {"$_"}) -join [Environment]::NewLine
$extension='.txt'
if(-not [string]::IsNullOrWhiteSpace($raw)){
    try{$null=ConvertFrom-Json -InputObject $raw -ErrorAction Stop;$extension='.json'}catch{}
}
[IO.File]::WriteAllText((Join-Path $evidence ($Name+$extension)),$raw,[Text.UTF8Encoding]::new($false))
@{utc=[DateTime]::UtcNow.ToString('o');exitCode=$code;arguments=$UnityArgs;sourceSha256=$sourceHash;output=($Name+$extension)} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $evidence ($Name+'.command.json')) -Encoding utf8
$raw
exit $code
