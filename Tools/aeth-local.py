#!/usr/bin/env python3
"""Operaciones locales acotadas. No modifica Assets ni inicia Unity por defecto."""
import argparse
import ctypes
import datetime as dt
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import uuid
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "ProyectoRPGRTS"
ASSETS = PROJECT / "Assets"
STATE = ROOT / "Docs/AI_STATE.md"
SECTIONS = {"estado":"Estado actual", "escena":"Escena principal", "sistemas":"Sistemas",
            "archivos":"Archivos importantes", "pruebas":"Últimas pruebas",
            "pendientes":"Problemas pendientes", "siguiente":"Siguiente tarea"}
ERROR = re.compile(r"error CS\d+|\b\w*Exception\b|P2_FAIL|scripts have compiler errors|Failed to (?:import|load)|MissingReference", re.I)
TEXT = {".unity", ".prefab", ".asset", ".mat", ".controller", ".anim", ".mixer"}
GUID = re.compile(r"\bguid:\s*([a-fA-F0-9]{32})\b")

def emit(data):
    print(json.dumps(data, ensure_ascii=False, indent=2))

def local(value, assets=False):
    path = Path(value)
    path = (path if path.is_absolute() else ROOT / path).resolve()
    base = ASSETS.resolve() if assets else ROOT
    if not path.is_relative_to(base) or any(part.lower()==".git" for part in path.relative_to(ROOT).parts):
        raise ValueError("Ruta fuera del alcance local permitido.")
    return path

def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()

def backup(values, label="manual"):
    files=set()
    for value in values:
        path=local(value)
        if not path.is_file():
            raise ValueError("El respaldo acepta archivos existentes y explícitos, no carpetas.")
        files.add(path)
        meta=Path(str(path)+".meta")
        if meta.is_file():
            files.add(local(meta))
    tag=dt.datetime.now(dt.timezone.utc).strftime("%Y%m%dT%H%M%SZ")
    target=ROOT/"LocalBackups"/(tag+"-"+label+"-"+uuid.uuid4().hex[:6])
    target.mkdir(parents=True,exist_ok=False)
    manifest=[]
    for source in sorted(files):
        relative=source.relative_to(ROOT)
        dest=target/relative
        dest.parent.mkdir(parents=True,exist_ok=True)
        shutil.copy2(source,dest)
        checksum=digest(source)
        if digest(dest)!=checksum:
            raise RuntimeError("El respaldo no coincide con su origen.")
        manifest.append({"path":relative.as_posix(),"sha256":checksum})
    (target/"manifest.json").write_text(json.dumps(manifest,indent=2),encoding="utf-8")
    return {"backup":str(target.relative_to(ROOT)),"files":len(manifest),"sha256":"PASS"}

def errors(path, limit=12):
    path=local(path)
    with path.open("rb") as stream:
        stream.seek(max(0,path.stat().st_size-256*1024))
        tail=stream.read().decode("utf-8",errors="replace").splitlines()
    lines=[]
    for line in tail:
        if ERROR.search(line):
            line=re.sub(r"(?i)((?:access_?token|password|authorization|api_?key)\s*[:=]\s*)\S+",r"\1[oculto]",line)
            if line not in lines:
                lines.append(line[:600])
    return {"log":str(path.relative_to(ROOT)),"tailBytes":min(path.stat().st_size,256*1024),
            "matches":len(lines),"errors":lines[-limit:],"note":"Resumen acotado, no demuestra ausencia global de errores."}

def assets(values, maximum=5000):
    selected=set()
    for value in values:
        path=local(value,assets=True)
        if not path.exists():
            raise ValueError("No existe el asset solicitado.")
        if path.is_dir():
            for directory, folders, files in os.walk(path,followlinks=False):
                folders[:]=[name for name in folders if not (Path(directory)/name).is_symlink()]
                selected.add(local(directory,assets=True))
                selected.update(local(Path(directory)/name,assets=True) for name in files)
                if len(selected)>maximum:
                    raise ValueError("Alcance demasiado grande. Selecciona una subcarpeta.")
        else:
            selected.add(path)
        meta=Path(str(path)+".meta")
        if meta.exists():selected.add(local(meta,assets=True))
    selected.update(Path(str(p)+".meta") for p in list(selected) if Path(str(p)+".meta").is_file())
    guids={}
    problems=[]
    external=set()
    skipped=0
    importers={}
    for path in sorted(selected):
        relative=str(path.relative_to(PROJECT))
        if path.suffix==".meta":
            source=Path(str(path)[:-5])
            if not source.exists():problems.append("Meta huérfano "+relative)
            content=path.read_text(encoding="utf-8-sig",errors="replace")
            match=re.search(r"^guid:\s*([a-fA-F0-9]{32})\s*$",content,re.M)
            if not match:problems.append("GUID inválido "+relative)
            elif match[1] in guids and guids[match[1]]!=relative:problems.append("GUID duplicado "+relative)
            else:guids[match[1]]=relative
            for name in ("ModelImporter","AudioImporter","TextureImporter"):
                if name+":" in content:importers[name]=importers.get(name,0)+1
        elif path!=ASSETS and not Path(str(path)+".meta").is_file():
            problems.append("Falta .meta "+relative)
    for path in selected:
        if not path.is_file() or path.suffix not in TEXT:continue
        if path.stat().st_size>2*1024*1024:
            skipped+=1
            continue
        content=path.read_text(encoding="utf-8-sig",errors="replace")
        if re.search(r"m_Script:\s*\{fileID:\s*0\}",content):
            problems.append("Referencia de script vacía "+str(path.relative_to(PROJECT)))
        external.update(g for g in GUID.findall(content) if g not in guids and not g.startswith("00000000"))
    return {"status":"FAIL" if problems else "PASS_STATIC","entries":len(selected),"guidCount":len(guids),
            "importerMetadata":importers,"problems":problems[:20],"problemCount":len(problems),
            "referencesOutsideScope":len(external),"largeFilesNotRead":skipped,
            "note":"Metadatos y referencias locales. Importación real requiere pruebas Unity filtradas. GUID fuera del alcance no implica asset ausente."}

def tests(path):
    run=ET.parse(local(path)).getroot()
    count={key:int(run.get(key,"0")) for key in ("total","passed","failed","skipped","inconclusive")}
    if count["total"]<=0:raise ValueError("El XML no contiene pruebas ejecutadas.")
    nonpassing=[]
    for case in run.iter("test-case"):
        if case.get("result")!="Passed":
            nonpassing.append({"name":case.get("fullname"),"result":case.get("result"),
                "message":(case.findtext("./failure/message") or case.findtext("./reason/message") or "")[:500]})
    return {**count,"result":run.get("result"),"nonPassing":nonpassing[:12]}

def busy():
    target=str(PROJECT).replace("'","''")
    code=r"""$ErrorActionPreference='Stop'; $target='"""+target+r"""'
Get-CimInstance Win32_Process -Filter "name='Unity.exe'" | ForEach-Object {
 $m=[regex]::Match($_.CommandLine,'-projectPath\s+(?:"([^"]+)"|(\S+))')
 if($m.Success){
  $p=$m.Groups[1].Value+$m.Groups[2].Value
  if([IO.Path]::GetFullPath($p).TrimEnd('\') -ieq $target.TrimEnd('\')){$_.ProcessId}
 }
}"""
    check=subprocess.run(["powershell.exe","-NoProfile","-NonInteractive","-Command",code],
                         capture_output=True,text=True,timeout=15)
    if check.returncode:raise RuntimeError("No se pudo comprobar qué proyecto usa Unity.")
    if check.stdout.strip():return check.stdout.strip().splitlines()
    lock=PROJECT/"Temp/UnityLockfile"
    if lock.exists():
        kernel=ctypes.WinDLL("kernel32",use_last_error=True)
        kernel.CreateFileW.argtypes=[ctypes.c_wchar_p,ctypes.c_uint32,ctypes.c_uint32,
                                     ctypes.c_void_p,ctypes.c_uint32,ctypes.c_uint32,ctypes.c_void_p]
        kernel.CreateFileW.restype=ctypes.c_void_p
        kernel.CloseHandle.argtypes=[ctypes.c_void_p]
        handle=kernel.CreateFileW(str(lock),0x80000000,0,None,3,0,None)
        if handle==ctypes.c_void_p(-1).value:return ["UnityLockfile ocupado o inaccesible"]
        kernel.CloseHandle(handle)
    return []

def unity(args):
    version=re.search(r"m_EditorVersion:\s*(\S+)",(PROJECT/"ProjectSettings/ProjectVersion.txt").read_text())[1]
    editor=Path("C:/Program Files/Unity/Hub/Editor")/version/"Editor/Unity.exe"
    if not editor.is_file():raise ValueError("El editor exacto no está instalado.")
    if args.mode=="test" and not args.filter:raise ValueError("Las pruebas requieren --filter explícito.")
    occupied=busy()
    if occupied:raise RuntimeError("Unity ya utiliza esta copia. PIDs/lock "+", ".join(occupied))
    if args.dry_run:
        emit({"status":"PLAN","mode":args.mode,"version":version,"filter":args.filter,"project":str(PROJECT),
              "runner":"Invoke-Production2.ps1" if args.mode=="test" else "Unity -batchmode -quit","started":False})
        return 0
    folder=PROJECT/"Logs/LocalTools"
    folder.mkdir(parents=True,exist_ok=True)
    guard=folder/"validation.lock"
    fd=os.open(guard,os.O_CREAT|os.O_EXCL|os.O_WRONLY)
    os.write(fd,str(os.getpid()).encode())
    os.close(fd)
    timed_out=False
    try:
        if busy():raise RuntimeError("Unity se abrió antes del lanzamiento. Validación cancelada.")
        stamp=dt.datetime.now(dt.timezone.utc).strftime("%Y%m%dT%H%M%SZ")+"-"+uuid.uuid4().hex[:6]
        log=folder/(stamp+".log")
        if args.mode=="test":
            old=[PROJECT/"Logs/P2-Tests.log",PROJECT/"Logs/P2-Tests-results.xml"]
            present=[str(p) for p in old if p.is_file()]
            if present:backup(present,"test-evidence")
            command=["powershell.exe","-NoProfile","-NonInteractive","-ExecutionPolicy","Bypass","-File",str(ROOT/"Tools/Invoke-Production2.ps1"),
                     "-Method","Tests","-TestFilter",args.filter,"-TimeoutMinutes",str(args.minutes)]
            if args.graphics:command.append("-Graphics")
            result=PROJECT/"Logs/P2-Tests-results.xml"
        else:
            command=[str(editor),"-projectPath",str(PROJECT),"-batchmode","-quit","-logFile",str(log)]
            if not args.graphics:command.append("-nographics")
        started=dt.datetime.now(dt.timezone.utc).timestamp()
        with log.open("w",encoding="utf-8") if args.mode=="test" else open(os.devnull,"w") as output:
            process=subprocess.Popen(command,cwd=ROOT,stdout=output,stderr=subprocess.STDOUT,
                                     creationflags=subprocess.CREATE_NO_WINDOW)
            try:code=process.wait(timeout=args.minutes*60+15)
            except subprocess.TimeoutExpired:
                timed_out=True
                emit({"status":"RUNNING_TIMEOUT","pid":process.pid,"lock":str(guard),"log":str(log),
                      "note":"Proceso conservado. Comprobarlo antes de volver a ejecutar."})
                return 2
        if args.mode=="test":
            if not result.exists() or result.stat().st_mtime<started-2:
                raise RuntimeError("Falta XML nuevo. Consultar el log del wrapper.")
            saved=folder/(stamp+"-results.xml")
            shutil.copy2(result,saved)
            summary=tests(saved)
            passed=code==0 and summary["failed"]==0 and summary["inconclusive"]==0 and summary["passed"]>0
            emit({"status":"PASS_WITH_SKIPS" if passed and summary["skipped"] else "PASS" if passed else "FAIL",
                  "tests":summary,"log":str(log.relative_to(ROOT))})
        else:
            relevant=errors(log)
            passed=code==0 and relevant["matches"]==0
            emit({"status":"PASS_COMPILE" if passed else "FAIL","exitCode":code,
                  "log":str(log.relative_to(ROOT)),"errors":relevant["errors"],
                  "note":"Compilación no prueba gameplay."})
        return 0 if passed else 1
    finally:
        if not timed_out:guard.unlink(missing_ok=True)

def update_state(section,text):
    title=SECTIONS[section]
    source=STATE.read_text(encoding="utf-8-sig")
    pattern=r"(?m)^## "+re.escape(title)+r"\n[\s\S]*?(?=^## |\Z)"
    if not re.search(pattern,source):raise ValueError("Sección no encontrada.")
    content=re.sub(pattern,lambda _: "## "+title+"\n"+text.strip()+"\n\n",source,count=1)
    if len(content.splitlines())>60:raise ValueError("AI_STATE excedería 60 líneas.")
    saved=backup([str(STATE)],"state")
    temporary=STATE.with_name(".AI_STATE-"+uuid.uuid4().hex+".tmp")
    temporary.write_text(content,encoding="utf-8")
    os.replace(temporary,STATE)
    return {"status":"UPDATED","section":title,"lines":len(content.splitlines()),"backup":saved["backup"]}

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    commands=parser.add_subparsers(dest="command",required=True)
    commands.add_parser("info")
    p=commands.add_parser("backup");p.add_argument("paths",nargs="+")
    p=commands.add_parser("errors");p.add_argument("log");p.add_argument("--limit",type=int,default=12,choices=range(1,31))
    p=commands.add_parser("assets");p.add_argument("paths",nargs="+")
    p=commands.add_parser("tests");p.add_argument("xml")
    p=commands.add_parser("state");p.add_argument("--section",required=True,choices=SECTIONS);p.add_argument("--text",required=True)
    p=commands.add_parser("unity");p.add_argument("mode",choices=["compile","test"])
    p.add_argument("--filter",default="");p.add_argument("--graphics",action="store_true")
    p.add_argument("--dry-run",action="store_true");p.add_argument("--minutes",type=int,default=10,choices=range(1,61))
    args=parser.parse_args()
    if args.command=="unity":return unity(args)
    if args.command=="info":
        emit({"project":str(PROJECT),"mainScene":"Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity",
              "sceneExists":(ASSETS/"01_Scenes/00_MAIN/AetherniaProduction2.unity").is_file(),"unityPids":busy(),
              "stateExists":STATE.is_file()})
    elif args.command=="backup":emit(backup(args.paths))
    elif args.command=="errors":emit(errors(args.log,args.limit))
    elif args.command=="assets":
        result=assets(args.paths);emit(result);return 1 if result["problemCount"] else 0
    elif args.command=="tests":
        result=tests(args.xml);emit(result);return 1 if result["failed"] or result["inconclusive"] or result["passed"]==0 else 0
    elif args.command=="state":emit(update_state(args.section,args.text))
    return 0

if __name__=="__main__":
    try:sys.exit(main())
    except (ValueError,RuntimeError,OSError,ET.ParseError,subprocess.SubprocessError) as error:
        emit({"status":"ERROR","message":str(error)})
        sys.exit(2)
