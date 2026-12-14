# Character V6 — corrección de calidad prioritaria
2026-11-29. Complementa V6.0, no cancela mecánicas ni reemplaza personajes.
- Tandas masivas PAUSADAS. Único nuevo piloto: ORC_Warrior desde Orc Warlord in Weathered Tribal Armor.png.
- Nueve referencias ahora identificadas; PM-3 es ELF_Warrior, confirmado por usuario.
- Conservar modelos anteriores, fuentes/ZIP, rig funcional y equipamiento independiente.
- Validar original high antes de reducir/riggear. Comparación: referencia / original real / optimizado Unity.
- Transferir detalles high→low mediante baking Normal/AO/materiales; no usar reducción indiscriminada.
- MCP actual: H3.1 detailed hasta2M tri; imagen/multivista/PBR/2K4K. H3.5 disponible en Web, no en enum MCP; no cambiar API.
- Una sola generación nueva: H3.1 detailed,1Mtri solicitados,4K/PBR. ≈55créditos documentales, rig posterior20; total orientativo75.
- Coste presentado en chat antes de generar. Cargo real/saldo posterior no consultables. Sin compras ni nuevas generaciones.
- V6 anterior: ELF_Mage96.052→35.000tri,63,56% reducción sin bake high-low; mapas2K. No publicarlo ni regenerarlo.
- Preview Blender anterior tenía luces inadecuadas para escala1m y materiales sin verificar; no demuestra calidad final URP.
- Aceptación humana visual pendiente; éxito de Tripo no aprueba el personaje.
- Reanudar otros personajes solo tras validar la calidad del piloto; nunca fusionar armas con cuerpos.
Fuentes oficiales: https://www.tripo3d.ai/product-doc/ai-3d-models/h-series-hd-model
Contrato de herramientas capturado en Tools/CharacterV6; operaciones/IDs en production-ledger.json.

## Checkpoint técnico
Orco único generado/optimizado/riggeado y probado en staging; reportes en ENTREGA_CHARACTER_V6_CALIDAD.md. Masivas siguen pausadas y no hay publicación. El fallo de bind inicial se conservó como QA_REJECTED. Retopologíaquad y aprobación humana permanecen pendientes.
