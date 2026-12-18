import bpy, json, os
from mathutils import Vector
out = 'E:/ProjectUnity/CFZA_V02/Assets/Art/Blender/EldritchDetail'
os.makedirs(out, exist_ok=True)
scene = bpy.context.scene
data = {'file':bpy.data.filepath, 'engine':scene.render.engine, 'camera':scene.camera.name if scene.camera else None, 'objects':[], 'materials':[]}
for o in scene.objects:
    d={'name':o.name,'type':o.type,'loc':list(o.location),'rot':list(o.rotation_euler),'scale':list(o.scale),'dim':list(o.dimensions),'hide':o.hide_render,'collections':[c.name for c in o.users_collection]}
    if o.type in {'MESH','CURVE'}:
        d['bounds']=[list(o.matrix_world @ Vector(v)) for v in o.bound_box]
        d['materials']=[m.name for m in o.data.materials if m]
    if o.type=='LIGHT': d['energy']=o.data.energy
    data['objects'].append(d)
for m in bpy.data.materials:
    data['materials'].append({'name':m.name, 'nodes': [{'name':n.name,'type':n.type} for n in m.node_tree.nodes] if m.node_tree else []})
with open(out+'/scene_info.json','w') as f: json.dump(data,f,indent=2)
print('SCENE_INSPECTED',len(data['objects']))
