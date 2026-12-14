from pathlib import Path
import struct,json,hashlib
root=Path(__file__).resolve().parents[3]
rows=[]
for p in (root/'Assets/SantaUI/Fonts/Source').glob('*.ttf'):
    raw=p.read_bytes();count=struct.unpack_from('>H',raw,4)[0]
    tables={}
    for i in range(count):
        tag,checksum,offset,length=struct.unpack_from('>4sIII',raw,12+16*i)
        tables[tag.decode('ascii')]=raw[offset:offset+length]
    data=tables['name'];format_,n,storage=struct.unpack_from('>HHH',data,0);names={}
    for i in range(n):
        platform,encoding,lang,id_,length,offset=struct.unpack_from('>HHHHHH',data,6+i*12)
        if id_ in [1,2,4,6,16,17] and (platform==3 or id_ not in names):
            names[id_]=data[storage+offset:storage+offset+length].decode('utf-16-be'if platform in [0,3]else'mac_roman',errors='replace')
    rows.append(dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(raw).hexdigest(),weightClass=struct.unpack_from('>H',tables['OS/2'],4)[0],variable='fvar'in tables,names=names))
(root/'docs/SantaUI/Evidence/FONT_SOURCE_METADATA.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print(json.dumps(rows))
