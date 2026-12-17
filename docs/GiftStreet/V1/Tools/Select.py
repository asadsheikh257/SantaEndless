"""Run from the checkout with the audited external staging directory as argument."""
from pathlib import Path
import sys,shutil,hashlib,math,wave,struct,random
stage=Path(sys.argv[1])
dst=Path('Assets/SantaGiftStreet/Private')
dst.mkdir(exist_ok=True,parents=True)
def copy(path):
    target=dst/path.name
    if target.exists():
        if target.read_bytes()!=path.read_bytes():raise ValueError(target)
    else: shutil.copyfile(path,target)
    print(path.name,hashlib.sha256(path.read_bytes()).hexdigest()[:12])
kay=next((stage/'pack_00').rglob('fbx(unity)'))
copy(kay/'holiday_bits_texture.png')
for n in 'present_A_blue present_B_green present_C_red present_D_white present_E_yellow train_locomotive football wreath lantern_decorated snowman_A snowman_B christmas_tree_decorated christmas_tree_withoutLights candycane_small mistletoe_A snowball_pile bell_decorated cookie'.split(): copy(kay/(n+'.fbx'))
copy(next(p for p in (stage/'pack_01').rglob('UAL1_Standard.fbx') if p.parent.name=='Unity'))
base=next((stage/'pack_02').rglob('Base Characters'))
for n in ['Male','Female']:copy(base/'Unity'/('Superhero_'+n+'_FullBody.fbx'))
for n in 'T_Eye_Brown T_Hair_1_BaseColor T_Hair_2_BaseColor T_Superhero_Female_Dark_BaseColor T_Superhero_Female_Light_BaseColor T_Superhero_Male_Dark T_Superhero_Male_Ligh'.split():
    copy(next(p for p in base.parent.rglob(n+'.png') if p.parent.name=='Textures'))
for n in 'Hair_Beard Hair_Buns Hair_Buzzed Hair_BuzzedFemale Hair_Long Hair_SimpleParted Eyebrows_Female Eyebrows_Regular'.split():
    copy(base.parent/'Hairstyles'/'Origin at 0'/'FBX (Unity)'/(n+'.fbx'))
# Original soft snow crunch. Two transients and a low resonant boot impact.
rng=random.Random(830)
samples=[]
prev=0
for j in range(6500):
    t=j/32000
    env=min(1,t*180)*math.exp(-24*t)+.27*math.exp(-60*abs(t-.067))
    prev=prev*.71+.29*rng.uniform(-1,1)
    samples.append(int(16900*env*(prev+.24*math.sin(560*t))))
with wave.open(str(dst.parent/'Footfall.wav'),'wb') as w:
    w.setparams((1,2,32000,len(samples),'NONE',''))
    w.writeframes(struct.pack('<%dh'%len(samples),*samples))
