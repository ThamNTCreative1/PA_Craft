"""Second visual pass, after evaluating the first rendered image."""
import bpy, math, random
from mathutils import Vector, Matrix
from mathutils.noise import noise_vector
random.seed(142)
# Functions and material references are shared with the first pass in Blender console.
for o in C.objects:
    if o.type=='CURVE':
        for sp in o.data.splines:
            for p in sp.bezier_points:
                p.handle_left_type='AUTO';p.handle_right_type='AUTO'
    if o.name.startswith(('Cloth | layered shoulder shroud','Cloth | diagonal torn train','Cloth | frayed selvedge','Cloth | hanging warp threads')):
        o.hide_render=True;o.hide_set(True)
    if o.name.startswith('Tissue | hanging sinew') and random.random()<.6:
        o.hide_render=True;o.hide_set(True)
    if o.name.startswith('Neural | branching axon'):
        o.data.bevel_depth*=.58
        if o.data.bevel_depth<.003 and random.random()<.5:o.hide_render=True;o.hide_set(True)
# Natural asymmetry prevents the rib cage reading as a manufactured ladder.
for o in C.objects:
    if o.name.startswith('Anatomy | rib '):
        o.data.bevel_depth*=random.uniform(.85,1.2)
        for sp in o.data.splines:
            for p in sp.bezier_points:
                p.co.z+=random.uniform(-.037,.037);p.co.x*=random.uniform(.97,1.04);p.radius*=random.uniform(.82,1.17)
        # Tilt ribs down and expose dark breathing spaces between them.
        for sp in o.data.splines:
            for p in sp.bezier_points:
                if p.co.y<-.15:p.co.z-=.045
    if o.name.startswith('Anatomy | intercostal'):o.data.bevel_depth*=1.7
def material_color(m,lo,hi):
    ramp=next(n for n in m.node_tree.nodes if n.type=='VALTORGB')
    ramp.color_ramp.elements[0].color=(*lo,1);ramp.color_ramp.elements[-1].color=(*hi,1)
material_color(bone,(.028,.018,.009),(.38,.29,.17))
material_color(cloth,(.004,.0007,.0015),(.13,.006,.010))
material_color(cloth2,(.012,.001,.002),(.23,.014,.018))
material_color(flesh,(.055,.009,.013),(.30,.075,.085))
for m in [cloth,cloth2]:
    p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Roughness'].default_value=.92;p.inputs['Specular IOR Level'].default_value=.18
    for n in m.node_tree.nodes:
        if n.type=='BUMP':n.inputs['Distance'].default_value*=.25
    wave=m.node_tree.nodes.new('ShaderNodeTexWave');wave.bands_direction='X';wave.inputs['Scale'].default_value=180;wave.inputs['Distortion'].default_value=3
    bump=m.node_tree.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.15;bump.inputs['Distance'].default_value=.0015
    old=p.inputs['Normal'].links[0].from_socket;m.node_tree.links.new(old,bump.inputs['Normal']);m.node_tree.links.new(wave.outputs['Color'],bump.inputs['Height']);m.node_tree.links.new(bump.outputs['Normal'],p.inputs['Normal'])
gold.node_tree.nodes.get('Principled BSDF').inputs['Emission Strength'].default_value=.35
# Deep tissue behind ribs, partial connective membranes and aged bone surface.
uv('Tissue | dark thoracic interior',(0,.04,3.81),(.70,.23,.96),tendon,seg=48,rings=32)
for side in [-1,1]:
    for i in range(13):
        z=4.62-i*.17;x=side*(.67+.08*sin(i))
        curve('Tissue | torn rib attachments',[(x,-.22,z),(x*.86,-.35,z-.07),(x*.68,-.40,z-.18)],random.uniform(.013,.023),tendon)
# Skull has shallow mineral relief, an irregular broken silhouette and a subtle tilt.
sk=bpy.data.objects.get('Anatomy | cranial vault')
for v in sk.data.vertices:
    n=noise_vector(v.co*22);v.co+=v.normal*(n.x*.007+n.y*.004)
head_terms=('cranial','orbital','supraorbital','zygomatic','maxilla','nasal','jaw ramus','mouth cavity','individual tooth')
rot=Matrix.Translation((0,-.12,5.85)) @ Matrix.Rotation(math.radians(-9),4,'Y') @ Matrix.Rotation(math.radians(-5),4,'X') @ Matrix.Translation((0,.12,-5.85))
for o in list(C.objects):
    if any(t in o.name for t in head_terms):o.matrix_world=rot @ o.matrix_world
    if 'individual tooth' in o.name:
        o.scale.x*=random.uniform(.75,1.1);o.scale.z*=random.uniform(.7,1.08)
    if 'orbital darkness' in o.name:o.scale*=.85
# Shoulder mantles and broad diagonal fabric masses with holes and torn boundaries.
def drape(name,side,start,end,width,phase,yfront,matl):
    vs=[];fs=[];N=100;M=22
    holes=[(random.uniform(.25,.93),random.uniform(.15,.85),random.uniform(.025,.075),random.uniform(.04,.16)) for _ in range(12)]
    for i in range(N+1):
        t=i/N
        cx=start[0]*(1-t)+end[0]*t+side*.16*sin(pi*t)+.15*sin(t*6+phase)*t
        z=start[1]*(1-t)+end[1]*t
        w=width*(.6+.45*sin(pi*t))*(1-t**5)
        for j in range(M+1):
            u=j/M;edge=1+.06*sin(t*73+phase)+.055*sin(t*129)
            x=cx+(u-.5)*w*edge
            y=yfront+.12*sin(t*5+phase)+.11*sin(u*3*pi+t*2+phase)+.035*sin(u*9*pi+t*8)
            zz=z+.1*sin(u*5+phase)*sin(pi*t)+.23*sin(u*22+phase)*t**8
            vs.append((x,y,zz))
    for i in range(N):
        for j in range(M):
            t=i/N;u=j/M
            if any(((t-a)/b)**2+((u-c)/d)**2<1+.22*sin(t*153+u*37) for a,c,b,d in holes):continue
            if i>88 and ((j*13)%17)/17<(i-88)/20:continue
            a=i*(M+1)+j;fs.append((a,a+1,a+M+2,a+M+1))
    me=bpy.data.meshes.new(name);me.from_pydata(vs,[],fs);me.materials.append(matl)
    o=bpy.data.objects.new(name,me);C.objects.link(o);o.matrix_world=body_matrix
    mw=o.matrix_world.copy();o.parent=root;o.matrix_world=mw
    for p in me.polygons:p.use_smooth=True
    so=o.modifiers.new('Woven edge thickness','SOLIDIFY');so.thickness=.009
    for k in range(10):
        j=random.choice([0,M]);i=random.randint(40,95);a=Vector(vs[i*(M+1)+j])
        curve('Cloth | fine torn thread',[a,a+Vector((.02,-.01,-.13)),a+Vector((random.uniform(-.09,.09),.02,-random.uniform(.18,.45)))],.0025,matl,radii=[1,.7,.03])
for side in [-1,1]:
    for k in range(5):
        drape('Cloth | broad sculpted mantle',side,(side*(.98+k*.13),4.67-k*.12),(side*(.25+k*.09),-2.6-random.uniform(0,1.1)),.85+k*.04,k*.7,.11+k*.045,cloth if k%2 else cloth2)
    for k in range(4):
        drape('Cloth | crossing wind-torn folds',side,(side*(.75+k*.12),2.2-k*.45),(-side*(.13+k*.09),-1.4-k*.67),.60,k*1.3,-.54-k*.04,cloth if k%2 else cloth2)
    # Heavy folded shoulder collar flows into the sleeve.
    for k in range(2):
        drape('Cloth | shoulder cape',side,(side*(.75+k*.12),4.75),(side*(1.55+k*.15),2.50-k*.25),.57,k,-.02,cloth)
# Veins on the exposed brain and irregular arterial connections.
for side in [-1,1]:
    for k in range(10):
        z=3.81+k*.065
        curve('Core | fine vascular network',[(side*.035,-.74,z),(side*.12,-.73,z+.025),(side*.19,-.72,z-.02),(side*.27,-.67,z+.03)],.003,tendon)
    for k in range(9):
        x=side*random.uniform(.12,.6)
        curve('Neural | chest nerve root',[(side*.17,-.69,4.28),(x,-.61,4.54),(x*1.8,-.30,4.76),(x*2.4,-.10,4.85)],.008,gold,radii=[1,.8,.5,.03])
# Strengthen the small hanging figures with torsos, skulls, ribs and pelvis.
for corpse in list(S.objects):
    if corpse.name.startswith('Marionette_3D_') and corpse.name.endswith('_Corpse'):
        # Existing local bound determines the scale without assuming the parent pivot.
        pts=[Vector(p) for p in corpse.bound_box];lo=min(p.z for p in pts);hi=max(p.z for p in pts);h=hi-lo
        def cp(v):return corpse.matrix_world @ Vector(v)
        mid=lo+h*.68
        for side in [-1,1]:
            for j in range(6):
                z=mid-j*h*.032
                curve('Captive | individual rib',[cp((0,-.015,z)),cp((side*h*.065,-.028,z-.014)),cp((side*h*.032,-.05,z-.04))],h*.006,bone,False)
        uv('Captive | mummified thorax',cp((0,.01,lo+h*.63)),(h*.05,h*.038,h*.13),tendon,False)
# Environment stone loses the uniform red tint, dark sculptural silhouettes gain blue separation.
env=bpy.data.materials.get('Mat_3D_BioCatacomb_Stone')
if env:material_color(env,(.004,.005,.012),(.055,.046,.064))
for o in S.objects:
    if o.type=='LIGHT':
        if o.name=='Deity_Front_Key_Light':o.data.energy=340
        elif o.name=='Lighting | soft anatomical key':o.data.energy=350
        elif o.name=='Lighting | cold blue edge':o.data.energy=600
        elif o.name=='Lighting | robe grazing light':o.data.energy=180
        elif o.name=='Brain_Core_Heartbeat_Light':o.data.energy=10
        elif o.name=='Blood_Moon_Rim_Light':o.data.energy*=.45
        elif o.name=='Abyss_Chasm_Uplight':o.data.energy*=.35
# A dedicated still camera leaves the source's animation camera untouched.
cam_data=bpy.data.cameras.new('Reference portrait camera');cam=bpy.data.objects.new('Reference portrait camera',cam_data);C.objects.link(cam)
cam.location=(.2,-22,.55);cam.rotation_euler=(Vector((0,0,.55))-cam.location).to_track_quat('-Z','Y').to_euler();cam_data.type='ORTHO';cam_data.ortho_scale=13.1;S.camera=cam
S.render.resolution_percentage=70;S.render.filepath=OUT+'/detail_preview_v2.png'
S.view_settings.exposure=-.35
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/eldritch_colossus_detailed.blend')
bpy.ops.render.render(write_still=True)
print('POLISH_COMPLETE')
