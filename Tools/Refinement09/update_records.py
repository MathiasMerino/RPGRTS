from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8-sig')
start=s.index('## REFINEMENT09');head=s[:start];tail=s[start:]
tail=tail.replace('| R09-INV | En desarrollo |','| R09-INV | Completado y verificado dirigido |')
tail=tail.replace('Drops/save-load PASS; se detect\u00f3 Canvas nulo y distorsi\u00f3n de aspecto, corregidos; validar captura final','36 checks PASS; figura3D activa/Animator/aspecto/8drops/save-load/capturas1920/1366. Canvas nulo, encuadre y controlador antiguo corregidos')
tail=tail.replace('| R09-REG | En desarrollo |','| R09-REG | Completado y verificado dirigido |')
tail=tail.replace('Production2 18/18 actual; EquipmentLoot y selecci\u00f3n final pendientes','Production2 18/18, EquipmentLoot 9/9; primer 8/9 por estado Animator ausente conservado/corregido. Cat\u00e1logo publicado305checks/12 y selecci\u00f3n17checks; no regresi\u00f3n global')
p.write_text(head+tail,encoding='utf-8')
p=root/'REGISTRO_CAMBIOS.md'
with p.open('a',encoding='utf-8') as f:f.write('\n- R09-QA: 305 checks/12 identidades publicadas; UI inventario36 y selecci\u00f3n17. EquipmentLoot primero8/9 por Animator.Play de estado inexistente en controlador antiguo; corregido con HasState, repetici\u00f3n9/9. Production2 18/18. Capturas finales con aspecto correcto y luz de estudio local, sin tocar c\u00e1maras jugables.\n')
print('Current scope records updated; previous failures retained.')
