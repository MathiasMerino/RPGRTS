# Dependencias externas R7

El juego Windows de la Release es jugable sin preparar el proyecto. Para editar o compilar el clon público se necesitan los recursos externos que se indican aquí. No se publican como archivos sueltos los originales de Asset Store ni las tres mallas recuperadas de esos paquetes. La copia de trabajo original permanece intacta.

- [Viking Village](https://assetstore.unity.com/packages/3d/environments/viking-village-3d-sample-project-29140).
- [Stylized Fantasy Pagan Village Demo](https://assetstore.unity.com/packages/3d/environments/fantasy/stylized-fantasy-pagan-village-demo-302012).
- [Nature Starter Kit 2](https://assetstore.unity.com/packages/3d/environments/nature-starter-kit-2-52977).

Adquirirlos/importarlos con la cuenta y licencia correspondientes. [Condiciones oficiales Asset Store](https://unity.com/legal/as-terms). Las adaptaciones de materiales/prefabs propias se conservan en Assets/Art/Environments/Aethernia. Las fuentes externas seleccionadas se encontraban en Assets/ThirdParty/VisualWorld06/{Viking,Pagan,Nature}; las tres mallas derivadas, en Assets/Art/Environments/Aethernia/VisualIntegration07/Meshes. Mantener rutas y GUID: no generar metas nuevas para sustituir las originales.

DEPENDENCIAS_EXTERNAS_R7.json contiene rutas, tamaños, SHA256 y GUID de las metas para comprobar una recuperación autorizada exacta. `python Tools/PublishR7/restore_external.py --source-project RUTA_PROYECTO_AUTORIZADO` comprueba los originales disponibles sin escribir; añadir `--apply` solo copia los archivos ausentes que coincidan exactamente, nunca sobrescribe archivos diferentes. Este manifiesto no descarga ni concede licencia de uso de los paquetes. Una importación nueva de todo el paquete puede necesitar la selección/adaptación documentada en GUIA_VISUAL_WORLD_06 y ENTREGA_VISUAL_INTEGRATION_07; no se ha certificado aquí una reconstrucción automática desde otra versión de Asset Store.

El puente Tripo es una herramienta de Editor opcional instalada fuera del repositorio en la máquina del autor. `prepare_clone.py` permite abrir otro clon sin aquella ruta absoluta; no modifica personajes ni gameplay. Si se necesita generar/importar desde Tripo, reinstalar el puente oficial por el método de Tripo. No se redistribuye su código sin licencia comprobada.

Las texturas PBR, modelos, animaciones y prefabs de producción Tripo de Aethernia sí se incluyen según la autorización expresa del autor. Los experimentos Meshy E17, originales ZIP, cachés, partidas y credenciales siguen excluidos. Los binarios FBX más grandes utilizan Git LFS; descargar también los objetos LFS al clonar.
