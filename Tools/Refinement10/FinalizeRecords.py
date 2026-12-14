from pathlib import Path
import json
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
base=root/'ProyectoRPGRTS/Logs/Refinement10'
for name,count in [('nunit-production2.json',18),('nunit-equipmentloot.json',9),('nunit-campaign45.json',2)]:
 d=json.loads((base/name).read_text(encoding='utf-8-sig'));assert d['status']=='completed' and d['summary']['passed']==count and d['summary']['failed']==0
assert json.loads((base/'guidance-qa.json').read_text(encoding='utf-8'))['passed']==43
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8-sig');at=s.index('## REFINEMENT10');head=s[:at];tail=s[at:]
tail=tail.replace('| R10-GUIDE | En desarrollo |','| R10-GUIDE | Completado y verificado dirigido |').replace('Reglas14checks. IV/V nativos2/2 desde guardadoIII; comprobaci\u00f3n final de UI pendiente','Reglas14 y gu\u00eda43checks, layouts HUD1\u20133 sin recorte; IV/V nativos2/2 desde guardadoIII')
tail=tail.replace('| R10-REG | En desarrollo |','| R10-REG | Completado y verificado dirigido |').replace('Compilaci\u00f3n actual sin errores; confirmar resultados finales de las dos suites','Production2 18/18, EquipmentLoot9/9 y MasterCampaignV8 2/2; compilaci\u00f3n sin errores nuevos. Son suites dirigidas, no regresi\u00f3n global')
p.write_text(head+tail,encoding='utf-8')
with (root/'REGISTRO_CAMBIOS.md').open('a',encoding='utf-8') as f:f.write('\n- R10-FINAL: gu\u00eda43 y reglas14PASS; Production2 18/18, EquipmentLoot9/9 y MasterCampaignV8 2/2. Previews128/12 repetidos tras ajuste final. MAIN limpia y sin Play; no nueva build. ENTREGA_REFINE10.md y REFINE10_REVIEW.html contienen resultados/l\u00edmites; revisi\u00f3n humana pendiente.\n')
print('Final results checked against current JSON receipts; records updated.')
