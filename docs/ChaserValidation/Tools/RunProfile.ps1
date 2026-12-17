param([Parameter(Mandatory=$true)][string]$ProjectPath,[Parameter(Mandatory=$true)][ValidateSet("BaselineV2","FinalV2","BaselineV3","FinalV3")][string]$Phase)
$ErrorActionPreference="Stop"
$repo=(Resolve-Path "$PSScriptRoot/../../..").Path
$cli="$env:LOCALAPPDATA/Unity/bin/unity.exe"
$evidence=Join-Path $repo "docs/ChaserValidation"
function Invoke-SantaValidationCommand {
 & $cli command --project-path $ProjectPath --caller plugin --skill unity-pipeline @args
 if($LASTEXITCODE){throw "Unity validation command failed $args"}
}
function Invoke-SantaValidationJob([string]$Entry,[string]$Setting,[int]$Timeout=360) {
 [IO.File]::WriteAllText((Join-Path $ProjectPath "Temp/job.txt"),$Setting)
 Invoke-SantaValidationCommand script run --file (Join-Path $ProjectPath "Temp/Chase.cs") --entry "Chase.$Entry" --timeout $Timeout
}
[IO.File]::WriteAllText((Join-Path $ProjectPath "Temp/root.txt"),$evidence)
$prefix=([IO.File]::ReadAllText((Join-Path $repo "docs/Stride/Tools/Lab.cs")) -split "public static class NormalRunDriver")[0].Replace("PolishTest ","ChaseTest ")
[IO.File]::WriteAllText((Join-Path $ProjectPath "Temp/Chase.cs"),$prefix+[IO.File]::ReadAllText((Join-Path $evidence "Tools/Chase.cs")))
Invoke-SantaValidationCommand script run --file (Join-Path $ProjectPath "Temp/Chase.cs") --dry-run
Invoke-SantaValidationJob Memory "$Phase 20 600 12345" 1800
Invoke-SantaValidationJob Controls "$($Phase)_Controls" 120
foreach($speed in @("0","7","12.5","18")){
 $rates=if($speed -eq "0"){@(60)}else{@(60,60,60,30)}
 for($trial=0;$trial -lt $rates.Length;$trial++){
  $rate=$rates[$trial]
  $label="$($Phase)_$($speed)_$($rate)_$($trial+1)"
  foreach($attempt in 1..3){
   $seed=12344+$attempt
   if($Phase.StartsWith("Final")){
    $reference=($label -replace "^Final","Baseline")
    if(Test-Path (Join-Path $evidence "Profiling/$reference.json")){
     $meta=Get-Content -Raw (Join-Path $evidence "Profiling/$reference.json")|ConvertFrom-Json
     if($meta.result -eq "ok"){$seed=$meta.seed}
    }
   }
   try{
    "$label attempt $attempt $(Get-Date -Format o)"|Set-Content (Join-Path $evidence "Profiling/Current.txt")
    Invoke-SantaValidationJob Perf "$label $speed $rate 120 30 $seed" 230
    $meta=Get-Content -Raw (Join-Path $evidence "Profiling/$label.json")|ConvertFrom-Json
    if($meta.elapsed -gt 122 -or $meta.sim -lt 149){throw "Trial did not meet wall and simulation durations"}
    break
   }catch{
    if(Test-Path (Join-Path $evidence "Profiling/$label.json")){
     foreach($ext in "csv","json"){
      Move-Item -LiteralPath (Join-Path $evidence "Profiling/$label.$ext") -Destination (Join-Path $evidence "Profiling/$($label)_attempt$attempt.$ext")
     }
    }
    $_|Out-String|Add-Content (Join-Path $evidence "Profiling/Interruptions.txt")
   }
  }
 }
}
"$Phase finished $(Get-Date -Format o)"|Set-Content (Join-Path $evidence "Profiling/$($Phase)_Finished.txt")
Invoke-SantaValidationCommand console status|Set-Content (Join-Path $evidence "Verification/$($Phase)_Console.txt")
