import bpy,json
o=bpy.data.objects.new('Probe',bpy.data.meshes.new('Probe'));bpy.context.collection.objects.link(o)
m=o.modifiers.new('Probe','TRIANGULATE')
print(json.dumps({'keep_custom_normals':hasattr(m,'keep_custom_normals'),'smart_project':[p.identifier for p in bpy.ops.uv.smart_project.get_rna_type().properties]}))
prefs=bpy.context.preferences.addons['cycles'].preferences
try:
 prefs.compute_device_type='CUDA';prefs.get_devices();print(json.dumps({'devices':[{'name':d.name,'type':d.type} for d in prefs.devices]}))
except Exception as ex:print(type(ex).__name__)
