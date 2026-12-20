from pathlib import Path
import hashlib,shutil,json,sys
site=Path(sys.argv[1]);out=site/'public'
for folder in ('Build','models'):
 (out/folder).mkdir(parents=True,exist_ok=True)
for p in Path("web/models").glob("*.bin"):shutil.copyfile(p,out/'models'/p.name)
page=Path('web/loader.html').read_text()
for p in Path('../cloud-build/Build').glob('cloud-build.*'):
 token=hashlib.sha256(p.read_bytes()).hexdigest()[:16]
 target='Build/'+token+p.name[11:]
 shutil.copyfile(p,out/target);page=page.replace('Build/public'+p.name[11:],target)
Path('base.html').write_text(page)
def header(glob,**headers):
 return dict(source=glob,headers=[dict(key=k,value=v) for k,v in headers.items()])
cache={'Cache-Control':'public,max-age=31536000,immutable'}
fresh={'Cache-Control':'no-cache'}
rules=[header('/Build/**',**cache),header('/models/**',**cache),header('/index.html',**fresh),header('/',**fresh)]
for ext,mime in [('wasm','application/wasm'),('data','application/octet-stream'),('bin','application/octet-stream')]:
 rules.append(header('**/*.'+ext,**{'Content-Type':mime}))
(site/'firebase.json').write_text(json.dumps(dict(firestore={'rules':'firestore.rules'},hosting=dict(public='public',headers=rules)),indent=2))
