"""Build a compact local gallery/test index from genuine Unity evidence, without Git."""
from pathlib import Path
from html.parser import HTMLParser
import json,xml.etree.ElementTree as ET
root=Path.cwd().resolve()
assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve(),"Wrong project"
folder=root/"ProyectoRPGRTS/Logs/KingdomManagement08"
tests=[]
for file in sorted(folder.glob("*.xml")):
    data=ET.parse(file).getroot()
    tests.append({"file":file.name,"result":data.get("result"),"total":data.get("total"),"passed":data.get("passed"),"failed":data.get("failed")})
(folder/"test-index.json").write_text(json.dumps(tests,ensure_ascii=False,indent=2),encoding="utf-8")
parts=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Gestión del reino 08</title>',
'<style>body{background:#171916;color:#e2dfd3;margin:32px;font:17px system-ui}h1,h2{color:#d4b370}img{width:100%;height:auto}section{max-width:1500px;margin:36px auto}figure{margin:0}figcaption{padding:10px}a{color:#dbc28b}p{max-width:1200px}</style>',
'<h1>Aethernia · Reino interactivo y progresión 08</h1><p>Capturas auténticas del Editor en Play Mode. Pruebas con entrada sintética/API y ranuras QA; no equivalen a teclado físico, audición ni aprobación artística humana. El fixture principal habilita los prerrequisitos del Capítulo I para concentrar la gestión; la build conserva la historia.</p>',
'<p><a href="GUIA_KINGDOM_MANAGEMENT_08.md">Cómo probar</a> · <a href="SISTEMAS_KINGDOM_08.md">Sistemas reutilizados</a> · <a href="../ProyectoRPGRTS/Logs/KingdomManagement08/test-index.json">Resultados archivados, incluidos fallos</a></p>']
for name,caption in [
("01-Nivel","Nivel anterior/nuevo, XP y mejoras; animación breve"),
("02-Centro-1366","Centro, población y costes reales de ascenso — 1366×768"),
("03-house","Vivienda: capacidad y mejora independiente"),
("03-farm","Granja: trabajadores, producción y activación"),
("03-workshop","Taller: producción y necesidades"),
("03-warehouse","Almacén: reservas y comercio"),
("03-barracks","Cuartel contextual"),
("04-Reclutamiento-1366","Perfiles y déficit concreto de oro — 1366×768"),
("05-Cola","Entrenamiento pagado después de entregar suministros"),
("06-Economia","Venta de producción, mantenimiento y encargos"),
("07-km08-supplies","Recogida física del lote"),
("07-km08-depot","Entrega en el depósito"),
("08-Culturas-1366","Culturas de la base y enlace al catálogo — 1366×768")]:
    file=folder/(name+".png")
    if file.exists():
        link="../ProyectoRPGRTS/Logs/KingdomManagement08/"+file.name
        parts.append(f'<section><h2>{caption}</h2><figure><a href="{link}"><img loading="lazy" src="{link}"></a><figcaption>{file.name}</figcaption></figure></section>')
parts.append('<p>El catálogo original tenía cinco perfiles habilitados y ocho plazas. Se habilitaron tres perfiles culturales ya preparados en una copia; modelos y reglas históricas conservados. Mantenimiento y transacciones son provisionales. La guía enumera límites y condiciones de prueba.</p></html>')
players=[]
for run in sorted(folder.glob("Player-*")):
    if not run.is_dir(): continue
    process=run/"process.json";result=run/"result.txt"
    record=json.loads(process.read_text(encoding="utf-8-sig")) if process.is_file() else {"evidence":str(run),"status":"INCOMPLETE_NO_PROCESS_SUMMARY"}
    record["result"]=result.read_text(encoding="utf-8") if result.exists() else "NOT_COMPLETED_NO_RESULT"
    players.append(record)
(folder/"player-index.json").write_text(json.dumps(players,ensure_ascii=False,indent=2),encoding="utf-8")
parts.insert(-1,'<section><h2>Windows QA</h2><p>Ventana oculta, partidas QA aisladas. Se conservan los fallos iniciales; compilar no verifica el gameplay.</p><a href="../ProyectoRPGRTS/Logs/KingdomManagement08/player-index.json">Resultados de procesos Windows</a></section>')
for run in reversed(sorted(folder.glob("Player-*"))):
    if not run.is_dir(): continue
    result=run/"result.txt"
    if not result.is_file() or not result.read_text(encoding="utf-8").startswith("PASS") or not (run/"01-village.png").is_file(): continue
    for name in ["01-village","02-building-preview","03-buildings","04-mission-ruins","05-continue"]:
        capture=run/(name+".png")
        if capture.is_file():
            link="../ProyectoRPGRTS/Logs/KingdomManagement08/"+run.name+"/"+capture.name
            parts.insert(-1,f'<section><h2>Windows: {name}</h2><img loading="lazy" src="{link}"><p>{run.name}</p></section>')
    break
gallery=root/"Docs/GALERIA_KINGDOM_MANAGEMENT_08.html"
gallery.write_text("\n".join(parts),encoding="utf-8")
class Check(HTMLParser):
    def __init__(self):super().__init__();self.links=[]
    def handle_starttag(self,tag,attrs):self.links.extend(v for k,v in attrs if k in ("src","href"))
parser=Check();parser.feed(gallery.read_text(encoding="utf-8"))
missing=[s for s in set(parser.links) if not (gallery.parent/s).is_file()]
assert not missing,missing
print(json.dumps({"gallery":str(gallery.relative_to(root)),"archived_test_runs":len(tests),"screenshots":len(list(folder.glob("*.png"))),"broken_links":missing},ensure_ascii=False))
