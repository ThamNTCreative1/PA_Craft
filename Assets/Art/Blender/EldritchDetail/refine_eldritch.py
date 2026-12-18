"""Detailed, reversible art pass for the open Eldritch Colossus Blender scene."""
import bpy, math, random, os, json
from mathutils import Vector, Matrix
from math import sin, cos, pi
random.seed(8291)
OUT='E:/ProjectUnity/CFZA_V02/Assets/Art/Blender/EldritchDetail'
S=bpy.context.scene
assert bpy.data.objects.get('Deity_Skull_3D'), 'Expected Eldritch source scene'
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_before_detail.blend',copy=True)
C=bpy.data.collections.new('06_Reference_Detail_Pass'); S.collection.children.link(C)
root=bpy.data.objects.get('Eldritch_Deity_Root')
body_matrix=bpy.data.objects['Deity_Ribcage_And_Spine_3D'].matrix_world.copy()
def link(o, body=True):
    for col in list(o.users_collection): col.objects.unlink(o)
    C.objects.link(o)
    if body:
        o.matrix_world=body_matrix @ o.matrix_world
        if root:
            mw=o.matrix_world.copy(); o.parent=root; o.matrix_world=mw
    return o
def hide(name):
    o=bpy.data.objects.get(name)
    if o: o.hide_render=True; o.hide_set(True); o['detail_pass_replaced']=True
def mat(name, dark, light, rough=.5, noise=9, bump=.08, metal=0, emit=0):
    m=bpy.data.materials.new(name); m.use_nodes=True
    n=m.node_tree.nodes; l=m.node_tree.links; p=n.get('Principled BSDF')
    p.inputs['Roughness'].default_value=rough; p.inputs['Metallic'].default_value=metal
    tex=n.new('ShaderNodeTexNoise'); tex.inputs['Scale'].default_value=noise; tex.inputs['Detail'].default_value=5
    tc=n.new('ShaderNodeTexCoord'); l.new(tc.outputs['Object'],tex.inputs['Vector'])
    ramp=n.new('ShaderNodeValToRGB'); ramp.color_ramp.elements[0].position=.22; ramp.color_ramp.elements[0].color=(*dark,1)
    ramp.color_ramp.elements[1].position=.79; ramp.color_ramp.elements[1].color=(*light,1)
    l.new(tex.outputs['Fac'],ramp.inputs[0]); l.new(ramp.outputs[0],p.inputs['Base Color'])
    fine=n.new('ShaderNodeTexNoise'); fine.inputs['Scale'].default_value=160; fine.inputs['Detail'].default_value=3; l.new(tc.outputs['Object'],fine.inputs['Vector'])
    b=n.new('ShaderNodeBump'); b.inputs['Strength'].default_value=.26; b.inputs['Distance'].default_value=bump; l.new(tex.outputs['Fac'],b.inputs['Height'])
    b2=n.new('ShaderNodeBump'); b2.inputs['Strength'].default_value=.22; b2.inputs['Distance'].default_value=bump*.14
    l.new(fine.outputs['Fac'],b2.inputs['Height']); l.new(b.outputs['Normal'],b2.inputs['Normal']); l.new(b2.outputs['Normal'],p.inputs['Normal'])
    if emit:
        p.inputs['Emission Color'].default_value=(*light,1); p.inputs['Emission Strength'].default_value=emit
    return m
bone=mat('Detail | old ivory, pores and mineral stains',(.065,.035,.018),(.62,.49,.30),.62,13,.014)
cloth=mat('Detail | oxblood woven shroud',(.011,.002,.004),(.24,.012,.018),.78,4,.045)
cloth2=mat('Detail | worn crimson fold edges',(.025,.003,.004),(.37,.024,.026),.71,7,.035)
flesh=mat('Detail | wet cerebral tissue',(.075,.009,.014),(.42,.12,.13),.34,19,.009)
flesh.node_tree.nodes.get('Principled BSDF').inputs['Subsurface Weight'].default_value=.12
tendon=mat('Detail | dried muscle and fascia',(.009,.003,.004),(.16,.026,.018),.52,24,.018)
void=mat('Detail | cavity shadow',(.001,.0005,.0005),(.008,.002,.002),.96,9,.005)
gold=mat('Detail | amber nerve sheath',(.16,.045,.008),(.78,.32,.065),.42,14,.005,emit=.65)
hot=mat('Detail | synapse hot core',(.3,.02,.002),(1,.25,.045),.3,5,.002,emit=5)
stone=mat('Detail | cold basalt ossuary',(.008,.009,.016),(.075,.06,.075),.92,8,.08)
def curve(name, pts, r, material, body=True, radii=None, cyclic=False):
    cu=bpy.data.curves.new(name,'CURVE'); cu.dimensions='3D'; cu.resolution_u=10; cu.bevel_depth=r; cu.bevel_resolution=3
    sp=cu.splines.new('BEZIER'); sp.bezier_points.add(len(pts)-1)
    for i,(p,co) in enumerate(zip(sp.bezier_points,pts)):
        p.co=co; p.handle_left_type='AUTO'; p.handle_right_type='AUTO'; p.radius=radii[i] if radii else 1
    sp.use_cyclic_u=cyclic
    o=bpy.data.objects.new(name,cu); C.objects.link(o); cu.materials.append(material)
    if body:
        o.matrix_world=body_matrix
        if root: mw=o.matrix_world.copy(); o.parent=root; o.matrix_world=mw
    return o
def uv(name, loc, scale, material, body=True, seg=24, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg,ring_count=rings,location=loc)
    o=bpy.context.object; o.name=name; o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if material:o.data.materials.append(material)
    for p in o.data.polygons:p.use_smooth=True
    return link(o,body)
def limb(name,a,b,r,body=True):
    a=Vector(a); b=Vector(b); d=b-a
    o=curve(name,[a,a+d*.18,a+d*.53,a+d*.84,b],r,bone,body,[1.35,.85,.69,.89,1.3])
    for k,p in enumerate((a,b)): uv(name+' joint '+str(k),p,(r*1.3,r*1.16,r*1.3),bone,body,16,10)
    return o
for name in ['Deity_Skull_3D','Deity_Jaw_3D','Skull_Socket_Void_L','Skull_Socket_Void_R','Skull_Nasal_Void','Deity_Ribcage_And_Spine_3D','Deity_Skeletal_Arm_Hand_Left_3D','Deity_Skeletal_Arm_Hand_Right_3D','Deity_Brain_Hemisphere_Left_3D','Deity_Brain_Hemisphere_Right_3D','Deity_Brain_Nerve_Roots_3D','Deity_Tattered_Crimson_Cloak_3D','Deity_Shredded_Cloth_Strips_3D','Deity_Halo_Lightning_Crown_3D','Eldritch_Neural_Tendril_Web_3D','Deity_Lower_Necrotic_Roots_3D']:
    hide(name)
# Skull: true recessed orbital cavities, nasal opening, maxilla and individual teeth.
skull=uv('Anatomy | cranial vault',(0,-.12,5.88),(.39,.33,.48),bone,False,64,40)
for side in [-1,1]:
    cutter=uv('orbital construction',(side*.174,-.40,5.91),(.143,.22,.145),None,False,40,24)
    bpy.context.view_layer.objects.active=skull
    mod=skull.modifiers.new('Deep orbital cavity','BOOLEAN'); mod.operation='DIFFERENCE'; mod.object=cutter
    bpy.ops.object.modifier_apply(modifier=mod.name); bpy.data.objects.remove(cutter,do_unlink=True)
    uv('Anatomy | orbital darkness',(side*.174,-.29,5.91),(.115,.05,.115),void)
    curve('Anatomy | supraorbital ridge',[(side*.045,-.43,6.035),(side*.16,-.44,6.07),(side*.30,-.34,6.02)],.027,bone)
    curve('Anatomy | zygomatic arch',[(side*.30,-.23,5.97),(side*.33,-.35,5.78),(side*.22,-.41,5.70)],.043,bone)
link(skull,True)
uv('Anatomy | maxilla',(0,-.30,5.64),(.205,.14,.15),bone)
uv('Anatomy | nasal aperture',(0,-.431,5.76),(.068,.025,.11),void)
curve('Anatomy | jaw ramus',[(-.29,-.15,5.77),(-.255,-.32,5.48),(-.12,-.43,5.43),(0,-.45,5.42),(.12,-.43,5.43),(.255,-.32,5.48),(.29,-.15,5.77)],.038,bone)
uv('Anatomy | mouth cavity',(0,-.36,5.52),(.19,.065,.085),void)
for i in range(12):
    x=(i-5.5)*.032; y=-.44+.09*(abs(x)/.19)**2
    for row in range(2):
        uv('Anatomy | individual tooth %02d %d'%(i,row),(x,y,5.59-row*.105),(.014,.027,.034 if row==0 else .024),bone,True,16,10)
# Fine branching skull sutures.
for x0 in [-.15,.08]:
    pts=[]
    for j in range(20):
        z=5.98+j*.016; x=x0+.012*sin(j*2.4)
        y=-.12-.33*math.sqrt(max(.02,1-((z-5.88)/.48)**2-(x/.39)**2))-.004
        pts.append((x,y,z))
    curve('Anatomy | cranial suture',pts,.0038,tendon)
# Cervical vertebrae and tendons.
for i in range(8):
    z=4.72+i*.092
    uv('Anatomy | cervical vertebra %02d'%i,(0,.02,z),(.115,.105,.047),bone)
for i in range(24):
    a=random.uniform(0,2*pi); x=.22*cos(a); y=.12*sin(a)
    curve('Anatomy | neck tendon',[(x,-.03+y,5.48),(x*.65,-.06+y*.8,5.15),(x*2.4,-.10+y,4.69)],random.uniform(.008,.018),tendon)
# Rib cage with tapered cartilage, sternum, intercostal shadow and individual vertebrae.
for i in range(12):
    z=4.62-i*.158; width=.56+.30*sin((i+1)/13*pi)
    for side in [-1,1]:
        pts=[(side*.09,.16,z+.06),(side*width,.05,z),(side*(width+.06),-.25,z-.10),(side*width*.66,-.43,z-.24),(side*.14,-.48,z-.24)]
        curve('Anatomy | rib %02d %s'%(i,side),pts,.043 if i<9 else .033,bone,radii=[.9,1.15,1,.72,.4])
        curve('Anatomy | intercostal fascia',[(side*.14,.13,z-.06),(side*width,-.06,z-.10),(side*width*.66,-.40,z-.29)],.013,tendon)
for i in range(20):
    z=4.8-i*.142
    uv('Anatomy | thoracic lumbar vertebra %02d'%i,(0,.13,z),(.105,.12,.058),bone)
    limb('Anatomy | transverse process',(-.16,.14,z),(.16,.14,z),.022)
curve('Anatomy | sternum',[(0,-.47,4.6),(0,-.49,4.25),(0,-.47,3.9),(0,-.44,3.35)],.055,bone)
for side in [-1,1]:
    curve('Anatomy | clavicle',[(0,-.34,4.64),(side*.40,-.30,4.72),(side*.82,-.10,4.65),(side*1.02,.02,4.48)],.057,bone)
    curve('Anatomy | iliac crest',[(side*.13,.05,2.47),(side*.49,-.03,2.62),(side*.59,-.08,2.40),(side*.35,-.22,2.12),(side*.13,-.22,2.08)],.067,bone)
# Brain core: two full hemispheres and tightly folded gyri, not spikes.
for side in [-1,1]:
    uv('Core | cerebral hemisphere',(side*.205,-.48,4.12),(.245,.23,.405),flesh,seg=48,rings=32)
    for row in range(10):
        z=3.80+row*.069; outer=.20*math.sqrt(max(.12,1-((z-4.12)/.4)**2))
        pts=[]
        for j in range(17):
            t=j/16; x=side*(.07+outer*t+.018*sin(t*4*pi+row)); zz=z+.022*sin(t*5*pi+row*.9)
            y=-.64-.07*sin(pi*t)+.03*cos(row)
            pts.append((x,y,zz))
        curve('Core | cortical gyrus',pts,.027+random.random()*.01,flesh)
    for i in range(7):
        z=3.86+i*.095
        curve('Core | pial vessel',[(side*.035,-.723,z),(side*.15,-.73,z+.04),(side*.3,-.66,z+.015)],.0045,tendon)
curve('Core | medulla and nerve trunk',[(0,-.49,3.83),(0,-.48,3.60),(.04,-.40,3.10),(0,-.26,2.25)],.072,tendon,radii=[1.4,1,.65,.25])
# Articulated arms: humerus, paired radius/ulna, carpals, palms and five fingers.
for side in [-1,1]:
    shoulder=(side*.99,.03,4.5); elbow=(side*1.83,-.06,3.69); wrist=(side*2.87,-.20,3.52)
    limb('Anatomy | humerus',shoulder,elbow,.074)
    limb('Anatomy | radius',(side*1.84,-.11,3.72),(side*2.87,-.25,3.56),.040)
    limb('Anatomy | ulna',(side*1.82,.02,3.62),(side*2.87,-.12,3.48),.035)
    for k in range(5):
        curve('Anatomy | arm muscle fibre',[(side*1.02,-.05+k*.022,4.46),(side*1.44,-.11+k*.018,4.03),(side*1.83,-.11,3.68),(side*2.40,-.25+k*.02,3.55),(side*2.87,-.21,3.52)],.012,tendon)
    for k in range(5):
        base=Vector((side*2.88,-.21+(k-2)*.045,3.52+(k-2)*.024))
        kn=Vector((side*(3.16+.035*sin(k)),-.23+(k-2)*.09,3.56+(k-2)*.07))
        if k==0:
            kn=Vector((side*3.0,-.44,3.68)); mid=kn+Vector((side*.06,-.045,.18)); tip=mid+Vector((-side*.06,0,.10))
        else:
            mid=kn+Vector((side*(.15+.02*k),-.02,.10)); tip=mid+Vector((-side*.02,-.035,.15+(3-k)*.018))
        limb('Anatomy | metacarpal',base,kn,.024)
        limb('Anatomy | proximal phalanx',kn,mid,.020)
        limb('Anatomy | distal phalanx',mid,tip,.015)
        curve('Anatomy | hand extensor',[base+Vector((0,-.028,0)),kn+Vector((0,-.028,0)),mid+Vector((0,-.02,0))],.006,tendon)
# Cloth panels: folded surfaces, irregular holes and individually frayed hems.
def ribbon(name, side, x0, z0, length, width, phase, front=False):
    verts=[]; faces=[]; rows=70; cols=10
    for i in range(rows+1):
        t=i/rows; z=z0-length*t; center=side*x0*(1-.72*t)+side*.22*sin(t*7+phase)*t
        if front:center=side*x0*(1-1.5*t)+.30*sin(t*4+phase)
        taper=(1-t)**.45; w=width*taper*(1+.23*sin(t*17+phase))
        for j in range(cols+1):
            u=j/cols; x=center+(u-.5)*w
            y=(.25 if not front else -.42)+.12*sin(t*8+phase)+.07*sin(u*5*pi+t*4)+.04*sin(t*23+u*9)
            zz=z+.07*sin(u*18+phase)*t*t
            verts.append((x,y,zz))
    holes=[(random.uniform(.28,.89),random.uniform(.1,.9),random.uniform(.014,.04),random.uniform(.07,.19)) for _ in range(8)]
    for i in range(rows):
        for j in range(cols):
            t=i/rows; u=j/cols
            if any(((t-a)/b)**2+((u-c)/d)**2<1 for a,c,b,d in holes):continue
            if i>rows-7 and random.random()<.22:continue
            a=i*(cols+1)+j; faces.append((a,a+1,a+cols+2,a+cols+1))
    me=bpy.data.meshes.new(name); me.from_pydata(verts,[],faces); me.materials.append(cloth if random.random()<.68 else cloth2)
    o=bpy.data.objects.new(name,me); C.objects.link(o); o.matrix_world=body_matrix
    if root:mw=o.matrix_world.copy(); o.parent=root; o.matrix_world=mw
    for p in me.polygons:p.use_smooth=True
    sol=o.modifiers.new('Thin woven thickness','SOLIDIFY'); sol.thickness=.008
    for j in [0,cols]:
        pts=[verts[i*(cols+1)+j] for i in range(0,rows+1,3)]
        curve('Cloth | frayed selvedge',pts,.004,tendon)
    for k in range(4):
        idx=random.randrange(25,65)*(cols+1)+random.choice([0,cols]); a=Vector(verts[idx])
        curve('Cloth | hanging warp threads',[a,a+Vector((.03,-.02,-.15)),a+Vector((random.uniform(-.08,.08),.03,-random.uniform(.25,.6)))],.0035,cloth,radii=[1,.65,.08])
for side in [-1,1]:
    for i in range(12):
        ribbon('Cloth | layered shoulder shroud %s %02d'%(side,i),side,.82+i*.069,4.67-i*.045,random.uniform(4.2,8.1),random.uniform(.24,.55),i*.91)
    for i in range(7):
        ribbon('Cloth | diagonal torn train %s %02d'%(side,i),side,random.uniform(.4,1.1),random.uniform(1.9,2.7),random.uniform(3.7,6.4),random.uniform(.18,.42),i*.83,True)
# Dangling organic sinews with tapered branch tips.
for i in range(65):
    side=random.choice([-1,1]); x=side*random.uniform(.08,.65); z=random.uniform(1.8,3.1); length=random.uniform(1.5,5.5)
    pts=[(x*(1-t*.55)+.10*sin(t*8+i),-.43+.06*sin(t*9+i),z-length*t) for t in [j/13 for j in range(14)]]
    curve('Tissue | hanging sinew',pts,random.uniform(.005,.015),tendon if i%5 else gold,radii=[max(.05,(1-j/13)**.7) for j in range(14)])
# Branching neural network: irregular roots, thin capillaries and warm localized nodes.
def branch(a,b,rad,depth,body=False):
    a=Vector(a); b=Vector(b); d=b-a; pts=[]
    for j in range(8):
        t=j/7; off=Vector((random.uniform(-.1,.1),random.uniform(-.06,.06),random.uniform(-.1,.1)))*sin(pi*t)
        pts.append(a+d*t+off)
    curve('Neural | branching axon',pts,rad,gold,body,[1,1,.9,.8,.7,.55,.32,.05])
    if depth:
        for j in [2,4,5]:
            start=pts[j]; length=d.length*random.uniform(.25,.5)
            direction=(d.normalized()+Vector((random.uniform(-1.4,1.4),random.uniform(-.3,.3),random.uniform(-1.3,1.3)))).normalized()
            branch(start,start+direction*length,rad*.5,depth-1,body)
for i in range(18):
    a=i*2*pi/18+random.uniform(-.1,.1)
    start=(.30*cos(a),.50,5.70+.40*sin(a)); end=(2.6*cos(a),.8+random.uniform(-.15,.15),5.8+2.5*sin(a))
    branch(start,end,.012,2,True)
for side in [-1,1]:
    for i in range(6):
        branch((side*random.uniform(.65,1.2),-.14,random.uniform(3.9,4.8)),(side*random.uniform(3.3,4.3),.2,random.uniform(2.5,6.0)),.012,2,True)
for o in list(S.objects):
    if o.name.startswith('Neural_Synapse_Node_3D'):
        o.data.materials.clear();o.data.materials.append(hot)
        p=o.matrix_world.translation
        for j in range(8):
            a=random.uniform(0,2*pi); L=random.uniform(.5,1.6)
            branch(p,p+Vector((cos(a)*L,random.uniform(-.25,.25),sin(a)*L)),.014,1,False)
# Preserve original environment, add fluted gothic pinnacles and ribbed arches.
for side in [-1,1]:
    for k in range(6):
        x=side*(2.4+k*.48); y=2.5+k*.9; top=random.uniform(-.5,2.5); bottom=-7-random.random()*3
        for j in range(5):
            a=j*2*pi/5
            curve('Ruins | weathered fluted spire',[(x+.13*cos(a),y+.13*sin(a),bottom),(x+.14*cos(a),y+.14*sin(a),top-.7),(x,y,top+.5)],.045,stone,False,[1.2,.8,.03])
        if k<5:
            curve('Ruins | pointed ribbed arcade',[(x,y,top-1.7),(x+side*.13,y,top-.45),(x+side*.33,y,top),(x+side*.50,y,top-.45),(x+side*.63,y,top-1.7)],.065,stone,False)
# Reduce uniformly white old emission, increase neutral form lighting and cool shadows.
for name in ['Mat_3D_Neural_Tendril','Mat_Neural_Pulse_3D']:
    m=bpy.data.materials.get(name)
    if m:
        p=m.node_tree.nodes.get('Principled BSDF')
        for socket in ['Emission Strength','Emission Color','Base Color']:
            for ln in list(p.inputs[socket].links):m.node_tree.links.remove(ln)
        p.inputs['Base Color'].default_value=(.35,.12,.025,1);p.inputs['Emission Color'].default_value=(1,.32,.055,1);p.inputs['Emission Strength'].default_value=.8
key=bpy.data.objects.get('Deity_Front_Key_Light')
if key:key.data.color=(1,.80,.65);key.data.energy=1050;key.data.shape='DISK';key.data.size=5
def area(name,loc,target,energy,color,size):
    d=bpy.data.lights.new(name,'AREA');d.energy=energy;d.color=color;d.shape='DISK';d.size=size
    o=bpy.data.objects.new(name,d);C.objects.link(o);o.location=loc;o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
area('Lighting | cold blue edge',(-4,1,5),(0,0,3),1450,(.30,.43,1),4)
area('Lighting | soft anatomical key',(-3,-5,7),(0,0,4),850,(1,.87,.72),3)
area('Lighting | robe grazing light',(4,-1,1),(0,0,1),700,(1,.16,.065),3)
S.render.engine='BLENDER_EEVEE';S.render.resolution_x=900;S.render.resolution_y=1600;S.render.resolution_percentage=70
S.render.image_settings.file_format='PNG';S.render.filepath=OUT+'/detail_preview.png'
S.view_settings.view_transform='AgX'
# Source camera animation and model animation remain intact; inspect at the current frame.
S['detail_pass']='Reference anatomy, layered frayed fabric, dendritic nerves, material and lighting refinement'
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_colossus_detailed.blend')
with open(OUT+'/detail_report.json','w') as f:json.dump({'added_objects':len(C.objects),'frame':S.frame_current,'blend':bpy.data.filepath},f,indent=2)
bpy.ops.render.render(write_still=True)
print('DETAIL_PASS_COMPLETE',len(C.objects))
