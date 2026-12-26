"""Check Unity's serialized links without opening the editor. Run from project root."""
from pathlib import Path
import re
assets=Path('Assets')
refs={}
for p in assets.rglob('*.meta'):
    m=re.search(r'^guid: (\w+)',p.read_text(encoding='utf-8-sig'),re.M)
    if m:
        assert m[1] not in refs,p
        refs[m[1]]=p.with_suffix('')
catalog=list((assets/'ScriptableObjects').glob('SKU*.asset'))
assert len(catalog)==113
codes=set()
for i,p in enumerate(sorted(catalog)):
    data=p.read_text()
    assert f'  id: {i}\n' in data
    codes.add(re.search(r'barcode: (\d+)',data)[1])
    target=refs[re.search(r'model: .*guid: (\w+)',data)[1]]
    assert target.stem==p.stem and target.exists()
    assert refs[re.search(r'm_Script: .*guid: (\w+)',data)[1]].stem=='ProductData'
assert len(codes)==113
for p in (assets/'Prefabs').glob('*.prefab'):
    for guid in re.findall(r'guid: (\w+)',p.read_text()):
        assert guid.startswith('00000000') or guid in refs and refs[guid].exists(),(p,guid)
for name in ['MainMenu','Game','Ending']:
    p=assets/'Scenes'/(name+'.unity')
    scene=p.read_text()
    linked=[refs[g] for g in re.findall(r'guid: (\w+)',scene) if g in refs]
    assert set(catalog)<=set(linked)
    assert assets/'Scripts/Core/GameManager.cs' in linked
    assert assets/'Prefabs/Register.prefab' in linked
    assert p.as_posix() in Path('ProjectSettings/EditorBuildSettings.asset').read_text()
print("PASS: 113 product records, unique barcodes, prefab links, 3 scenes and build settings")
