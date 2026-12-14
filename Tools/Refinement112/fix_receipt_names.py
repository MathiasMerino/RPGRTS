from pathlib import Path
import json,hashlib
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
logs=r/'ProyectoRPGRTS/Logs/Refinement112';p=r/'Tools/Refinement112/Invoke-WindowsQA.ps1'
t=p.read_text(encoding='utf-8-sig');t=t.replace("('Logs/Refinement112/windows-'+$Mode.ToLower()+'-process.json')","('Logs/Refinement112/windows-'+$key+'-process.json')");p.write_text(t,encoding='utf-8')
legacy=logs/'windows-legacy-process.json';portable=json.loads(legacy.read_text(encoding='utf-8-sig'));assert 'windows-portable-legacy-' in portable['folder'] and portable['exitCode']==0
(logs/'windows-portable-legacy-process.json').write_text(json.dumps(portable,indent=2),encoding='utf-8')
raw=logs/'windows-legacy-20261207-004347';summary=(raw/'result.txt').read_text(encoding='utf-8-sig').splitlines()[0];assert summary=='PASS 193 checks'
input_hash=hashlib.sha256((raw/'final-input.json').read_bytes()).hexdigest()
receipt={'folder':str(raw),'exe':str(r/'Builds/AetherniaAlpha043Windows/Aethernia.exe'),'pid':10508,'version':'0.4.3','mode':'Legacy','exitCode':0,'inputsUnchanged':True,'inputs':{'final-input.json':input_hash},'summary':summary,'receiptNote':'Compact raw-run receipt reconstructed from retained result/log and observed successful command after fixing portable receipt-name collision. Original raw result/log and portable receipt retained; no new test claimed.'}
legacy.write_text(json.dumps(receipt,indent=2),encoding='utf-8')
assert (Path(portable['folder'])/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS 193 checks')
print('Raw193 yportable193: recibos separados; resultados originales conservados.')
