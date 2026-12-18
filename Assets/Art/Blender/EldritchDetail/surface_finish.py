import bpy,math,random,json
from mathutils import Vector
random.seed(405)
OUT='E:/ProjectUnity/CFZA_V02/Assets/Art/Blender/EldritchDetail'
S=bpy.context.scene
C=bpy.data.collections['06_Reference_Detail_Pass']
flesh=bpy.data.materials['Detail | wet cerebral tissue']
for o in list(C.objects):
    if o.type=='MESH' and o.name.startswith('Cloth |') and not o.hide_render:
        sub=o.modifiers.new('Soft worn fabric edges','SUBSURF');sub.levels=1;sub.render_levels=2
        o.modifiers.move(len(o.modifiers)-1,0)
    if o.name.startswith(('Core | cortical gyrus','Core | pial vessel','Core | fine vascular network')):
        o.hide_render=True;o.hide_set(True)
    if o.name.startswith('Anatomy | orbital darkness'):
        o.hide_render=False;o.hide_set(False)
def surface_line(name,points,radius,source):
    d=bpy.data.curves.new(name,'CURVE');d.dimensions='3D';d.resolution_u=8;d.bevel_depth=radius;d.bevel_resolution=4
    sp=d.splines.new('BEZIER');sp.bezier_points.add(len(points)-1)
    for p,co in zip(sp.bezier_points,points):p.co=co;p.handle_left_type='AUTO';p.handle_right_type='AUTO'
    d.materials.append(flesh);o=bpy.data.objects.new(name,d);C.objects.link(o)
    o.matrix_world=source.matrix_world.copy();mw=o.matrix_world.copy();o.parent=source.parent;o.matrix_world=mw
for src in [o for o in C.objects if o.name.startswith('Core | cerebral hemisphere')]:
    # Sphere was applied in the first pass: its local radii remain .245/.23/.405.
    for row in range(11):
        zn=-.87+row*.166;limit=math.sqrt(1-zn*zn)*.93;points=[]
        for j in range(41):
            t=j/40;xn=(t*2-1)*limit
            zz=zn+.042*math.sin(t*6*math.pi+row*.73)+.015*math.sin(t*13*math.pi)
            yy=-math.sqrt(max(.012,1-xn*xn-zz*zz))
            points.append((.245*xn,.23*yy-.008,.405*zz))
        surface_line('Core | convoluted cortical surface',points,.022+random.random()*.005,src)
    # Temporal folds follow the silhouette of both lobes.
    for side in [-1,1]:
        points=[]
        for j in range(32):
            zz=-.75+j/31*1.5;xx=side*(.91*math.sqrt(1-zz*zz)+.025*math.sin(j))
            yy=-math.sqrt(max(.01,1-xx*xx-zz*zz))
            points.append((xx*.245,yy*.23-.004,zz*.405))
        surface_line('Core | lateral temporal fold',points,.019,src)
hero=bpy.data.objects['Reference portrait camera'];close=bpy.data.objects['Anatomy detail camera']
close.data.ortho_scale=4.6;close.location.z=4.8;close.rotation_euler=(Vector((0,-.05,4.3))-close.location).to_track_quat('-Z','Y').to_euler()
S.camera=hero;S.render.resolution_x=1080;S.render.resolution_y=1920;S.render.filepath=OUT+'/eldritch_detailed_portrait.png'
bpy.ops.render.render(write_still=True)
S.camera=close;S.render.resolution_x=1200;S.render.resolution_y=1200;S.render.filepath=OUT+'/eldritch_anatomy_closeup.png'
bpy.ops.render.render(write_still=True)
S.camera=hero;S.render.resolution_x=1080;S.render.resolution_y=1920;S.render.filepath=OUT+'/eldritch_detailed_portrait.png'
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_colossus_detailed.blend')
with open(OUT+'/detail_report.json','w') as f:
    json.dump({'blend':bpy.data.filepath,'backup':OUT+'/eldritch_before_detail.blend','detail_objects_total':len(C.objects),'visible_detail_objects':sum(not o.hide_render for o in C.objects),'portrait':OUT+'/eldritch_detailed_portrait.png','closeup':OUT+'/eldritch_anatomy_closeup.png','source_geometry':'preserved; replaced objects hidden','source_camera':'preserved; new portrait and close-up cameras added','completed':True},f,indent=2)
print('SURFACE_FINISH_SAVED')
