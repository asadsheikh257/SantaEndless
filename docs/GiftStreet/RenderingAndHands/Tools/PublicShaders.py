from pathlib import Path
import subprocess,sys
kit=Path(sys.argv[1]);patch=(kit/'Patches/01_CurvedURP.patch').read_text()
folder=Path('Temp/RH/PublicShaders');folder.mkdir(exist_ok=True)
for name in ['CurvedCharacter.shader','CurvedCharacterTransparent.shader']:
 path='Assets/Runner/Shaders/'+name
 base=subprocess.check_output(['git','show','ba34fb47701b63ff94c044ccfdb2f66a57dd8c5d:'+path]).decode().replace('\r\n','\n')
 sec=next(s for s in patch.split('diff --git ') if s.startswith('a/'+path+' '))
 add='\n'.join(l[1:] for l in sec.splitlines() if l.startswith('+') and not l.startswith('+++'))+'\n'
 public=base.replace('    SubShader\n',add+'    SubShader\n',1)
 assert 'SantaSurface.cginc' not in public
 (folder/name).write_text(public)
 # Native import test receives a unique name, keeping Shader.Find stable.
 old='Runner/Curved Character Transparent' if 'Transparent' in name else 'Runner/Curved Character'
 native=public.replace('Shader "'+old+'"','Shader "GiftStreet/Review '+name+'"',1)
 Path('Assets/SantaGiftStreet/Generated/RHGeneric'+name).write_text(native)
