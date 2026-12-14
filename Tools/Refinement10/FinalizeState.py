from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8')
s=s.replace('Regresi\u00f3n IV/V y validaci\u00f3n de niveles1\u20133 en curso; fixture de regla inicial necesit\u00f3 revisi\u00f3nCampaign v\u00e1lida.','IV/V2/2 repetido; reglas14 y gu\u00eda43PASS, HUD niveles1\u20133 sin recorte. Fixture inicial corregido.')
s=s.replace('Terminar regresi\u00f3n dirigida, repetir gu\u00eda/presentaci\u00f3n despu\u00e9s del ajuste final y dejar MAIN limpia sinPlay.','Final: Production2 18/18, EquipmentLoot9/9 y MasterCampaignV8 2/2; previews128/12 repetidos.')
s=s.replace('Actualizar CHECKLIST/REGISTRO y galer\u00eda breve; aceptaci\u00f3n art\u00edstica humana/pliegues/balance pendientes.','CHECKLIST/REGISTRO/ENTREGA_REFINE10.md/REFINE10_REVIEW.html actualizados; humano/pliegues/balance pendientes.')
s=s.replace('Editor temporalmente bajo QA, autoTick/backgroundtrue; restaurarfalse al terminar.','Editor listo: MAIN limpia/seleccionada, Play detenido, autoTick/backgroundfalse;0errores/0avisos actuales.')
p.write_text(s,encoding='utf-8');assert len(s.splitlines())<=60
print('AI_STATE finalized:',len(s.splitlines()),'lines')
