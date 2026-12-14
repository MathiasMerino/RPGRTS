from pathlib import Path
import json,shutil,hashlib
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
r=json.loads((root/'Tools/WorldV10/arc-source-receipt.json').read_text())
target=root/r['temporaryNativeTestInput']
assert hashlib.sha256(target.read_bytes()).hexdigest()==r['sha256'],'Temporary input changed unexpectedly; preserve and inspect'
shutil.copy2(root/r['backup'],target)
print('Historical Chapter III QA input restored byte-for-byte; new I–III checkpoints retained separately.')
