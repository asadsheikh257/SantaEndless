param($phase)
$u="$HOME/AppData/Local/Unity/bin/unity.exe"
$p="$HOME/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe"
$d='docs/AnimationPolish'
function Invoke-Stage($entry){
 & $u command script run --caller plugin --skill unity-pipeline --file "$d/Tools/BaselineStates.generated.cs" --entry "BaselineStates.$entry" --timeout 140
 if($LASTEXITCODE){throw $entry}
}
if($phase -ne 'before'){Invoke-Stage Menu}
foreach($state in 'Home','Running'){
 if($state -eq 'Running'){Invoke-Stage Ready}
 foreach($i in 1..3){
 if($state -eq 'Running'){Invoke-Stage Run}
 & $p -B "$d/Tools/record_profile.py" "${phase}_$state$i" 90 GCAlloc
 if($LASTEXITCODE){throw "$state$i"}
 }
}
