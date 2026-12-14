from pathlib import Path
root=Path(__file__).resolve().parents[3]
source=(root/'docs/SantaCorrections/Tools/RuntimeHarness.cs').read_text(encoding='utf-8-sig')
start=source.index(' static D3Item[] items=')
method=source.index(' public static async Task Drive(',start)
brace=source.index('{',method);depth=1;end=brace+1
while depth:
    depth+= (source[end]=='{')-(source[end]=='}');end+=1
output='''// Reuses the previously exercised obstacle-avoidance keyboard driver, without changing game state.
public static class UiAutopilot {
 static System.Threading.Tasks.Task Key(UnityEngine.InputSystem.Key key,string reason)=>Harness.Tap(key);
'''+source[start:end]+'\n}\n'
(root/'docs/SantaUI/Tools/UiAutopilot.cs').write_text(output,encoding='utf-8')
