import bpy,json
print(json.dumps({'quadriflow':[p.identifier for p in bpy.ops.object.quadriflow_remesh.get_rna_type().properties],'bake':[p.identifier for p in bpy.ops.object.bake.get_rna_type().properties],'version':bpy.app.version_string}))
