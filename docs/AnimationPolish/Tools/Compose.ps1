$d="docs/AnimationPolish"
$g=(Get-Content "$d/Tools/GameplayChecks.generated.cs" -Raw).Replace('static D3Item Spawn','public static D3Item Spawn')
$g+"\n".Replace('\n',"`n")+(Get-Content "$d/Tools/Film.cs" -Raw)|Set-Content Temp/Film.cs
