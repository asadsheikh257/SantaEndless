"""Insert reviewed URP subshaders while retaining the owner's existing blocks."""
from pathlib import Path
import sys,re
kit=Path(sys.argv[1]);patch=(kit/'Patches/01_CurvedURP.patch').read_text()
for name in ['CurvedCharacter.shader','CurvedCharacterTransparent.shader']:
 p=Path('Assets/Runner/Shaders')/name
 section=next(s for s in patch.split('diff --git ') if s.startswith('a/'+p.as_posix()+' '))
 addition='\n'.join(l[1:] for l in section.splitlines() if l.startswith('+') and not l.startswith('+++'))+'\n'
 s=p.read_text();assert 'SEUniversalForwardOnly' not in s
 s=s.replace('    SubShader\n',addition+'    SubShader\n',1)
 if Path('Assets/Runner/Shaders/SantaSurface.cginc').exists():
  s=s.replace('#include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"','#include "SantaSurface.cginc"\n            #include "Assets/Runner/Shaders/SantaCurvedURP.hlsl"')
 p.write_text(s)
