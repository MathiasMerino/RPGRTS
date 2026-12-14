"""Package an already successful local build without overwriting previous deliverables."""
from pathlib import Path
import hashlib,json,struct,zipfile
root=Path.cwd().resolve()
if root!=Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve():raise SystemExit("Wrong project")
folder=root/"Builds/Aethernia_Windows_Test_01"
evidence=root/"ProyectoRPGRTS/Logs/WindowsPlayable01"
exe=folder/"CronicasDeAethernia.exe"
for p in (exe,folder/"UnityPlayer.dll",folder/"CronicasDeAethernia_Data/globalgamemanagers"):
    if not p.is_file():raise SystemExit("Missing required build file: "+str(p))
if "result=Succeeded" not in (evidence/"build.txt").read_text():raise SystemExit("No successful build report")
with exe.open("rb") as f:
    if f.read(2)!=b"MZ":raise SystemExit("Not a Windows executable")
    f.seek(0x3c);offset=struct.unpack("<I",f.read(4))[0];f.seek(offset)
    if f.read(4)!=b"PE\0\0" or struct.unpack("<H",f.read(2))[0]!=0x8664:raise SystemExit("Expected Windows x64 PE")
readme=folder/"LEEME.txt"
if not readme.exists():
    readme.write_text("CRÓNICAS DE AETHERNIA — WINDOWS TEST 01\n\nEjecuta CronicasDeAethernia.exe. Conserva toda esta carpeta, especialmente CronicasDeAethernia_Data, UnityPlayer.dll y MonoBleedingEdge.\nNo necesitas abrir Unity. Nueva partida permite elegir Guerrero, Mago o Monje. Continuar recupera la partida de esta versión.\nWASD movimiento; E interacción; I inventario; C personaje; J diario; B construcción en territorio; M mapa; K reino; ESC cerrar/cancelar. Shift + botón central orbita: no hay sprint nuevo.\nEn Opciones puedes cambiar resolución y modo ventana/pantalla completa.\nNo hay progreso offline. Las partidas antiguas de Unity se conservan en su ubicación previa; esta versión utiliza su ubicación persistente con el nombre Crónicas de Aethernia.\nResultados y límites de las pruebas: Docs/ENTREGA_WINDOWS_PLAYABLE_01.md en el proyecto local.\n",encoding="utf-8")
files=sorted(p for p in folder.rglob("*") if p.is_file() and p.name!="SHA256SUMS.txt")
hashes={p.relative_to(folder).as_posix():hashlib.file_digest(p.open("rb"),"sha256").hexdigest() for p in files}
(folder/"SHA256SUMS.txt").write_text("".join(f"{digest}  {name}\n" for name,digest in hashes.items()),encoding="utf-8")
archive=root/"Builds/Aethernia_Windows_Test_01.zip"
if archive.exists():raise SystemExit("ZIP already exists; preserve it")
with zipfile.ZipFile(archive,"x",zipfile.ZIP_DEFLATED,compresslevel=4,allowZip64=True) as z:
    for p in sorted(folder.rglob("*")):
        if p.is_file():z.write(p,"Aethernia_Windows_Test_01/"+p.relative_to(folder).as_posix())
with zipfile.ZipFile(archive) as z:
    bad=z.testzip()
    if bad:raise SystemExit("ZIP CRC error: "+bad)
report={"files":len(files)+1,"folder_bytes":sum(p.stat().st_size for p in folder.rglob("*") if p.is_file()),"zip_bytes":archive.stat().st_size,
        "zip_sha256":hashlib.file_digest(archive.open("rb"),"sha256").hexdigest(),"zip_crc":"PASS","pe":"AMD64 0x8664"}
(evidence/"package.json").write_text(json.dumps(report,indent=2),encoding="utf-8")
print(json.dumps(report))
