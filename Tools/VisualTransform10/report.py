"""Read existing Unity evidence. No authoring, Git, downloads or new Unity instance."""
from pathlib import Path
import csv,statistics,json,hashlib,html
R=Path(__file__).resolve().parents[2];assert R==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME")
F=R/"ProyectoRPGRTS/Logs/VisualTransform10"
A=R/"ProyectoRPGRTS/Assets/Art/Environments/Aethernia/PictorialSlice10"
def measure(tag):
    p=F/(tag+"-performance.csv")
    if not p.exists():return None
    rows=list(csv.DictReader(p.open(encoding="utf-8-sig")))
    output={"samples":len(rows),"unique_frames":len({r["frame"] for r in rows}),"context":"Editor snapshots with CLI auto-tick, not standalone Windows FPS"}
    for key in ["cpu_ms","gpu_ms","draw_calls","triangles"]:
        values=sorted(float(r[key]) for r in rows if float(r[key])>0)
        output[key]={"median":round(statistics.median(values),3),"p95":round(values[int((len(values)-1)*.95)],3)} if values else {"status":"NOT_AVAILABLE"}
    return output
source=R/"ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity"
assert hashlib.sha256(source.read_bytes()).hexdigest()==(F/"source-sha256.txt").read_text().strip()
results={"source_scene_unchanged":True,"before":measure("before"),"initial_after_rejected":measure("after-r1"),"after":measure("after"),
    "prefabs":[str(p.relative_to(R/"ProyectoRPGRTS")) for p in sorted((A/"Prefabs").glob("*.prefab"))],
    "materials":[str(p.relative_to(R/"ProyectoRPGRTS")) for p in sorted((A/"Materials").glob("*.mat"))],
    "models":json.loads((Path(__file__).parent/"Staging/geometry-audit.json").read_text()),
    "notes":["Original geometry-count diagnostic failed on unreadable meshes; revised counter uses GetIndexCount. Failed evidence retained.",
             "No human art approval, physical keyboard/audio session or Windows FPS claim. Only a 28 m sector in a validation copy.",
             "Baseline/after capture and movement results belong to automatic QA with isolated slots."]}
(F/"summary.json").write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding="utf-8")
before="../ProyectoRPGRTS/Logs/VisualTransform10/before-1920.png"
after="../ProyectoRPGRTS/Logs/VisualTransform10/after-1920.png"
for p in ["before-1920.png","after-1920.png"]:assert (F/p).is_file(),p
page='''<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Sector pictórico 10</title>
<style>body{margin:30px;background:#141b16;color:#e2dfc8;font:17px system-ui}h1,h2{color:#d2b779}a{color:#dbc68c}figure{margin:0}img{width:100%;display:block}main{max-width:1700px;margin:auto}.compare{position:relative}.compare>img{position:relative}.over{position:absolute;inset:0;clip-path:inset(0 50% 0 0)}input{width:100%;margin:18px 0}pre{white-space:pre-wrap;background:#202820;padding:20px;font-size:14px}p{max-width:1200px}</style>
<main><h1>Aethernia · primer sector 3D pictórico</h1>
<p>Capturas auténticas de Play Mode, mismo encuadre 1920×1080. La campaña original permanece intacta. Izquierda de la división: después; derecha: antes. Mueve el control para comparar.</p>
<div class="compare"><img src="BEFORE"><div class="over" id="overlay"><img src="AFTER"></div></div>
<input type="range" min="0" max="100" value="50" aria-label="Comparación antes después" oninput="document.getElementById('overlay').style.clipPath='inset(0 '+(100-this.value)+'% 0 0)'">
<h2>Después · imagen completa</h2><a href="AFTER"><img src="AFTER"></a>
<h2>Antes · imagen completa</h2><a href="BEFORE"><img src="BEFORE"></a>
<h2>Medición y límites</h2><p>Datos del Editor con control automatizado. Draw calls y triángulos incluyen la actividad del Editor; FrameTiming es una muestra del entorno local, no una prueba de FPS Windows. La primera versión se rechazó por oclusión y exceso de envíos. Los fallos de instrumentación se conservaron. Revisión artística humana pendiente.</p>
<pre>METRICS</pre><p><a href="../ProyectoRPGRTS/Logs/VisualTransform10/summary.json">Resultados y recursos</a> · <a href="ENTREGA_VISUAL_TRANSFORM_10.md">Guía e informe</a></p></main></html>'''
page=page.replace("BEFORE",before).replace("AFTER",after).replace("METRICS",html.escape(json.dumps({k:results[k] for k in ["before","initial_after_rejected","after"]},ensure_ascii=False,indent=2)))
(R/"Docs/GALERIA_VISUAL_TRANSFORM_10.html").write_text(page,encoding="utf-8")
print(json.dumps({"campaign_unchanged":True,"prefabs":len(results["prefabs"]),"materials":len(results["materials"]),"before":results["before"],"after":results["after"]},ensure_ascii=False))
