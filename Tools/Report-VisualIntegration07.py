"""Index focused import and recorded Play evidence; no Git, downloads or Unity launch."""
from pathlib import Path
from collections import Counter
import csv,html,json
root=Path.cwd().resolve()
assert root==Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME").resolve(),"Wrong project"
p=root/"ProyectoRPGRTS"; logs=p/"Logs/VisualIntegration07"
packages=json.loads((p/"Logs/VisualWorld06/package-summary.json").read_text(encoding="utf-8-sig"))
vendors={"Viking Village":"Viking","Nature Starter":"Nature","Stylized fantasy":"Pagan","Medieval Fantasy":"MedievalDemo"}
rows=[]
for package in packages:
    vendor=next((v for k,v in vendors.items() if k in package["name"]),"")
    folder=p/"Assets/ThirdParty/VisualWorld06"/vendor
    files=[f for f in folder.rglob("*") if f.is_file() and f.suffix!=".meta"] if folder.exists() else []
    c=Counter(f.suffix.lower() for f in files)
    rows.append({"Paquete":package["name"],"Cache":package["archive"],"Importado":str(folder.relative_to(p)) if files else "No",
       "Archivos":len(files),"Prefabs":c[".prefab"],"Modelos":sum(c[e] for e in (".fbx",".obj")),
       "Materiales":c[".mat"],"Texturas":sum(c[e] for e in (".png",".tif",".tga",".psd",".jpg")),"Escenas":c[".unity"]})
def csvwrite(path,rows):
    if not rows:return
    with path.open("w",encoding="utf-8-sig",newline="") as out:
        w=csv.DictWriter(out,fieldnames=list(rows[0]),delimiter=";");w.writeheader();w.writerows(rows)
csvwrite(root/"Docs/INVENTARIO_VISUAL_INTEGRATION_07.csv",rows)
usage=[]
for file in sorted(logs.glob("*-asset-usage.json")):
    for item in json.loads(file.read_text(encoding="utf-8-sig"))["Items"]:
        item={"Toma":file.stem,**item}
        item["Estado"]="Contribución visible medida" if item["ChangedPixels"]>item["NoisePixels"] else "Fuera de encuadre/oculto" if item["Instances"] else "Preparado, no instanciado"
        usage.append(item)
csvwrite(root/"Docs/USO_REAL_VISUAL_07.csv",usage)
parts=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia · Integración visual 07</title>',
'<style>body{margin:32px;background:#171816;color:#e7dfcf;font:17px system-ui}h1,h2{color:#d5b36c}section{margin:35px 0}figure{margin:0}img{width:100%;height:auto}.pair{display:grid;grid-template-columns:1fr 1fr;gap:12px}figcaption{padding:8px;color:#c9c3b3}a{color:#e0c689}p{max-width:1100px}</style>',
'<h1>Aethernia · Integración visual y evolución del reino 07</h1><p>Capturas auténticas de Play Mode a 1920×1080, cámara del juego. Comparaciones con el mismo encuadre. Prerrequisitos de campaña preparados como fixture QA; promoción, costes, construcción, producción, mejoras y carga utilizan operaciones reales.</p>']
for title,names in [
 ("Camino · antes y después",["before-road","after-road"]),
 ("Aldea · antes y después",["before-village","after-village"]),
 ("Centro nivel 2 · fallo anterior y corrección",["before-center-2","after-center-2"]),
 ("Centro nivel 1 → 2",["after-center-1","after-center-2"]),
 ("Centro nivel 2 → 3",["after-center-2","after-center-3"]),
 ("Vivienda · compra individual",["after-house-1","after-house-2"]),
 ("Cuartel · compra individual",["after-barracks-1","after-barracks-2"]),
 ("Persistencia · reino 3",["after-center-3","after-reload"])]:
    parts.append("<section><h2>"+title+"</h2><div class='pair'>")
    for name in names:
        link="../ProyectoRPGRTS/Logs/VisualIntegration07/"+name+".png"
        parts.append(f'<figure><a href="{link}"><img loading="lazy" src="{link}"></a><figcaption>{html.escape(name)}</figcaption></figure>' if (logs/(name+".png")).exists() else "<p>Captura pendiente: "+name+"</p>")
    parts.append("</div></section>")
parts.append('<h2>Origen y límites</h2><p><a href="USO_REAL_VISUAL_07.csv">Instancias, mallas, materiales y contribución de píxeles</a> · <a href="INVENTARIO_VISUAL_INTEGRATION_07.csv">Caché frente a importación</a> · <a href="ENTREGA_VISUAL_INTEGRATION_07.md">Informe y pruebas</a></p>')
parts.append("<p>Centro 2: VisualIntegration07/Prefabs/Command_Realm2, composición de VillageE07/VillageInn_55x6m + ArtEnv01. Nivel 3 añade Command_Realm3_Defenses. Vivienda y Cuartel: variantes de KingdomEvolution02/Mejora_house y Mejora_barracks, basadas en StoneCottage. Terreno: copias con mapas Viking mudslide/wetmud. Árboles: mallas Nature recuperadas sin regenerar Tree Creator. Acabado comercial y evaluación artística humana pendientes.</p></html>")
(root/"Docs/GALERIA_VISUAL_INTEGRATION_07.html").write_text("\n".join(parts),encoding="utf-8")
print(json.dumps({"packages":len(rows),"usage_rows":len(usage),"gallery":"Docs/GALERIA_VISUAL_INTEGRATION_07.html"},ensure_ascii=False))
