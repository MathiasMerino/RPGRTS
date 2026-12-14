"""Summarize already-recorded Unity evidence; never starts tests, generators, or Git."""
from pathlib import Path
import json,statistics,html
R=Path(__file__).resolve().parents[2]
assert R==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME")
F=R/"ProyectoRPGRTS/Logs/ArtAutonomy"
def read(name):return json.loads((F/name).read_text(encoding="utf-8-sig"))
summary={"integration":read("main-integrated.json"),"connections":read("connections.json"),"changes":read("changes.json"),
         "render":read("final-render-stats.json"),"classes":read("main-classes.json"),
         "testRuns":{n:read(n)["summary"] for n in ["quality-tests.json","construction-tests.json","kingdom-tests.json"]}}
for label in ["before","after","main"]:
    rows=read(label+"-timings.json")
    result={"samples":len(rows),"uniqueFrames":len({r["frame"] for r in rows})}
    for k in ["cpu","gpu","drawCalls","triangles","targetTextureBytes"]:
        values=sorted(float(r[k]) for r in rows if float(r[k])>=0)
        result[k]={"median":round(statistics.median(values),3),"p95":round(values[int((len(values)-1)*.95)],3)}
    result["batches"]="NOT_AVAILABLE" if all(r["batches"]<0 for r in rows) else statistics.median(r["batches"] for r in rows if r["batches"]>=0)
    summary[label]=result
summary["limits"]=["Editor samples, not standalone Windows FPS or GPU-only benchmark.",
"Before/after comparison is within the same editor session; scene views and tools can affect results.",
"Tripo CLI reported zero available/frozen credits; Studio balance and Edge login not verified.",
"Native desktop automation unavailable. Blender process found; direct Store executable launch denied; no Blender models claimed.",
"No new Tripo models generated, no credits used, no purchases, no Git."]
assert summary["integration"]["protectedGameplayComponents"]>0
assert all(r["failed"]==0 for r in summary["testRuns"].values())
(F/"summary.json").write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding="utf-8")
base="../ProyectoRPGRTS/Logs/ArtAutonomy/"
parts=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Integración artística autónoma</title><style>body{margin:28px;background:#151b16;color:#e8e1ce;font:17px system-ui}main{max-width:1600px;margin:auto}img{width:100%;height:auto}a,h1,h2{color:#d4b579}.pair{display:grid;grid-template-columns:1fr 1fr;gap:14px}figure{margin:0}pre{white-space:pre-wrap;background:#222b23;padding:15px;font-size:14px}</style><main>',
'<h1>Aethernia · mejora integrada en la campaña</h1><p>Capturas auténticas de Unity Play Mode. Las imágenes de antes/después usan la candidata al mismo encuadre; la última confirma el resultado en la escena principal. Materiales, relieve y vegetación tridimensionales. No se declara acabado comercial ni aprobación artística humana.</p>']
for title,left,right in [("Distancia de juego","before-game.png","after-game.png"),("Vista cercana","before-near.png","after-near.png")]:
    parts.append('<h2>'+title+'</h2><div class="pair">')
    for name,caption in [(left,"Antes"),(right,"Después")]:
        assert (F/name).is_file()
        parts.append(f'<figure><a href="{base+name}"><img src="{base+name}"></a><figcaption>{caption}</figcaption></figure>')
    parts.append('</div>')
parts.append(f'<h2>Escena principal integrada</h2><a href="{base}main-game.png"><img src="{base}main-game.png"></a><p>Aethernia_Chapter01_Gameplay.unity · acceso habitual Open Chapter I Gameplay.</p>')
parts.append('<h2>Resultados y límites</h2><pre>'+html.escape(json.dumps({k:summary[k] for k in ["testRuns","before","after","main"]},ensure_ascii=False,indent=2))+'</pre>')
parts.append('<p>Medición del Editor; no garantiza FPS Windows. La memoria corresponde a las 50 texturas seleccionadas, no a toda la VRAM. Batches no disponible en esta sesión. No se mide optimización real por un único tiempo de GPU.</p><p><a href="ENTREGA_ART_AUTONOMY_01.md">Guía e informe breve</a> · <a href="'+base+'summary.json">Evidencia técnica</a></p></main></html>')
(R/"Docs/GALERIA_ART_AUTONOMY_01.html").write_text("\n".join(parts),encoding="utf-8")
print(json.dumps({"directedTests":sum(r["total"] for r in summary["testRuns"].values()),"failures":0,"protectedGameplayComponents":summary["integration"]["protectedGameplayComponents"],"before":summary["before"],"after":summary["after"]},ensure_ascii=False))
