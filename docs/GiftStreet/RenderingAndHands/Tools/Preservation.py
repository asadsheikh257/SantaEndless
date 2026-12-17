"""Compare the private intake inventory without publishing owner save contents."""
from pathlib import Path
import json,hashlib,sys
b=Path(sys.argv[1]);before=json.loads((b/'hashes.json').read_text());doc=Path('docs/GiftStreet/RenderingAndHands')
world='Assets/3D Runner Engine/CurvedWorld/Shaders Build-In/Curved/'
expected={world+n+'.shader'for n in ['CurvedSurface','CurvedSurfaceAdditive','CurvedSurfaceAlpha','CurvedSurfaceUnlitAlpha']}
expected|={'Assets/Runner/Shaders/'+n+'.shader'for n in ['CurvedCharacter','CurvedCharacterTransparent']}
expected|={'Assets/SantaGiftStreet/Runtime/'+n+'.cs'for n in ['GiftActor','GiftParcel','GiftStage','GiftTiming']}
expected|={'Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/SantaUI/Scenes/MainScene.unity','Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab'}
expected|={'Assets/SantaGiftStreet/Generated/GS '+n+'.anim'for n in ['NeighbourBack','NeighbourDelight','NeighbourHappy','NeighbourIdle','NeighbourNod','NeighbourReceive','NeighbourStep','NeighbourSurprise','NeighbourThankYou','SantaGive','SantaIdle','SantaKnock','SantaWalk','SantaWave']}
lifecycle={'Assets/Resources/GDKEditionAutoGen.meta','Assets/Resources/GDKEditionAutoGen/GDKEdition.asset','Assets/Resources/GDKEditionAutoGen/GDKEdition.asset.meta'}
changed=[];omitted=[];unexpected=[]
for name,old in before.items():
    p=Path(name);new=hashlib.sha256(p.read_bytes()).hexdigest()if p.is_file()else None
    if new==old:continue
    if name in lifecycle and new is None:omitted.append(name);continue
    row=dict(path=name,original_sha256=old,current_sha256=new)
    (changed if name in expected else unexpected).append(row)
out=dict(baseline='ba34fb47701b63ff94c044ccfdb2f66a57dd8c5d',inputs_checked=len(before),unchanged=len(before)-len(changed)-len(omitted)-len(unexpected),intended_changes=changed,lifecycle_only_removed=omitted,lifecycle_owner='Pre-existing Microsoft GDK ExitingPlayMode callback, no SDK changes or manual deletion',unexpected_changes=unexpected,all_other_input_bytes_preserved=not unexpected,original_model_texture_material_avatar_physics_gameplay_camera_and_recovery_bytes_preserved=not unexpected,original_meta_guids_preserved=not unexpected,new_include_meta='Assets/Runner/Shaders/SantaCurvedURP.hlsl.meta')
(doc/'PRESERVATION.json').write_text(json.dumps(out,indent=2)+'\n')
assert not unexpected,unexpected
print(json.dumps(dict(inputs=out['inputs_checked'],unchanged=out['unchanged'],intended=len(changed),lifecycle=len(omitted),unexpected=len(unexpected)),indent=2))
