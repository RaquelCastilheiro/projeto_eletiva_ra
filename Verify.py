from pathlib import Path
from zipfile import ZipFile
from hashlib import sha256
import csv
a=Path('Builds/HELION_AR.apk')
with ZipFile(a) as z:
 assert z.testzip() is None
 assert sha256(a.read_bytes()).hexdigest()==Path('Builds/HELION_AR.apk.sha256').read_text(encoding='utf-8-sig').strip().lower()
 libs=[s for s in z.namelist() if s.startswith('lib/arm64-v8a/')]
 print(libs)
 for name in ['libil2cpp.so','libUnityARCore.so']:
  assert any(s.endswith(name) for s in libs), name
with open('ASSET_MANIFEST.csv',encoding='utf-8-sig') as f:
 rows=list(csv.DictReader(f))
 for r in rows:
  p=next(Path('Assets/Helion/Resources').rglob(r['title']+'.'+r['format'].lower()))
  assert sha256(p.read_bytes()).hexdigest()==r['sha256'].lower(),p
 print('VERIFIED',len(rows))
with ZipFile('../HELION_AR_1.5_Unity.zip') as z:
 assert z.testzip() is None
 assert z.read('Builds/HELION_AR.apk')==a.read_bytes()
 assert not any(n.lower().endswith(('.keystore','.jks','.pfx','.pem','.key')) for n in z.namelist())
 assert any(n.endswith('NOTAS_1.5.md') for n in z.namelist())
 assert any(n.endswith('Builds/Jupiter24x.png') for n in z.namelist())
 assert any(n.endswith('Builds/MarteRASimulada.png') for n in z.namelist())
 assert any(n.endswith('Builds/Testes.txt') for n in z.namelist())
 for n in z.namelist():
  if not n.endswith('/') and n.startswith(('Assets/','Packages/','ProjectSettings/','Licenses/')):
   assert z.read(n)==Path(n).read_bytes(),n
 print('OK',len(z.namelist()))


with open('INVENTARIO_HELION.csv',encoding='utf-8-sig') as f:
 items=list(csv.DictReader(f))
 for item in items:
  assert sha256(Path(item['file']).read_bytes()).hexdigest()==item['sha256'].lower(),item['file']
 print('INVENTORY',len(items))