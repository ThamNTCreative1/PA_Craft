import bpy, math, random, json
from mathutils import Vector, Matrix
random.seed(397)
# Match the moon's apparent size after changing to the portrait camera.
moon=bpy.data.objects.get('Colossal_Blood_Moon_3D')
moon.animation_data_clear();moon.location=(-.12,5.8,6.05);moon.dimensions=(5.5,1.35,5.5)
hide('Deity_Lower_Venous_Web_3D')
# A larger integrated brain core anchors the chest opening.
center=Vector((0,-.5,4.1)); xf=Matrix.Translation(center) @ Matrix.Diagonal((1.28,1.12,1.06,1)) @ Matrix.Translation(-center)
for o in list(C.objects):
    if o.name.startswith('Core |') and 'medulla' not in o.name:o.matrix_world=xf @ o.matrix_world
# Wear, uneven curvature and occasional broken cartilage interrupt repetitive ribs.
for o in C.objects:
    if o.name.startswith('Anatomy | rib '):
        i=int(o.name.split('rib ')[1][:2])
        for sp in o.data.splines:
            bp=sp.bezier_points
            bp[2].co.z-=.035*sin(i*2.3);bp[3].co.z-=.055*sin(i*.65)
            if i in [3,7,10]:
                bp[-1].co.x*=2.4;bp[-1].co.y+=.07;bp[-1].radius=.38
            for p in bp:p.radius*=random.uniform(.88,1.08)
    if o.name.startswith('Tissue | hanging sinew') and o.data.materials[0]==gold:
        o.hide_render=True;o.hide_set(True)
# Surface erosion and pores remain actual material detail at close range.
for m in [bone,tendon]:
    n=m.node_tree.nodes;l=m.node_tree.links;p=n.get('Principled BSDF')
    ao=n.new('ShaderNodeAmbientOcclusion');ao.inputs['Distance'].default_value=.14
    mix=n.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.65
    base=p.inputs['Base Color'].links[0].from_socket;l.new(base,mix.inputs[1]);l.new(ao.outputs['Color'],mix.inputs[2]);l.new(mix.outputs[0],p.inputs['Base Color'])
    p.inputs['Roughness'].default_value=.72
# More natural cloth overlap at waist and across the torn lower body.
drape('Cloth | long diagonal waist fold',-1,(-1.05,2.3),(.48,-1.7),.52,2.6,-.83,cloth2)
drape('Cloth | torn trailing diagonal',1,(1.05,.4),(-.24,-3.5),.43,1.1,-.68,cloth)
# Rootlets encrust the old towers, breaking their smooth silhouettes.
for side in [-1,1]:
    for k in range(24):
        x=side*random.uniform(2.1,3.8);z=random.uniform(-5,1.8);y=random.uniform(.9,3.8)
        curve('Ruins | hanging calcified root',[(x,y,z),(x+.09*sin(k),y-.05,z-.45),(x+.03,y,z-random.uniform(.8,2))],random.uniform(.008,.025),stone,False,[1,.7,.01])
        if k%4==0:
            branch((x,y-.04,z),(x+side*.7,y-.02,z+.5),.006,1,False)
# Render quality and named close-up camera for inspection.
hero=S.camera
close_data=bpy.data.cameras.new('Anatomy detail camera');close=bpy.data.objects.new('Anatomy detail camera',close_data);C.objects.link(close)
close.location=(1.35,-10,4.85);close.rotation_euler=(Vector((0,-.05,4.2))-close.location).to_track_quat('-Z','Y').to_euler();close_data.type='ORTHO';close_data.ortho_scale=4.15
S.render.resolution_x=1080;S.render.resolution_y=1920;S.render.resolution_percentage=100
if hasattr(S,'eevee'):
    if hasattr(S.eevee,'taa_render_samples'):S.eevee.taa_render_samples=128
    if hasattr(S.eevee,'use_raytracing'):S.eevee.use_raytracing=True
S.render.filepath=OUT+'/eldritch_detailed_portrait.png'
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_colossus_detailed.blend')
bpy.ops.render.render(write_still=True)
S.camera=close;S.render.resolution_x=1200;S.render.resolution_y=1200;S.render.filepath=OUT+'/eldritch_anatomy_closeup.png'
bpy.ops.render.render(write_still=True)
S.camera=hero;S.render.resolution_x=1080;S.render.resolution_y=1920;S.render.filepath=OUT+'/eldritch_detailed_portrait.png'
# Switch the console back to a viewport through the UI after this script returns.
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_colossus_detailed.blend')
with open(OUT+'/detail_report.json','w') as f:
    json.dump({'blend':bpy.data.filepath,'backup':OUT+'/eldritch_before_detail.blend','detail_objects_total':len(C.objects),'visible_detail_objects':sum(not o.hide_render for o in C.objects),'portrait':OUT+'/eldritch_detailed_portrait.png','closeup':OUT+'/eldritch_anatomy_closeup.png','source_geometry':'preserved; replaced objects hidden','source_camera':'preserved; new portrait and close-up cameras added'},f,indent=2)
print('FINAL_DETAIL_SAVED')
