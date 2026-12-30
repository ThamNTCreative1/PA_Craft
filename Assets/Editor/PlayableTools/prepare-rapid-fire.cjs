// Offline asset preparation only. No runtime dependency and no package installation.
// Usage: node Assets/Editor/PlayableTools/prepare-rapid-fire.cjs
const fs = require('fs');
const path = require('path');
const zlib = require('zlib');
const root = path.resolve(__dirname, '../..');
const output = path.join(root, 'Playable/Models');
fs.mkdirSync(output, {recursive:true});
const ident = () => [1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1];
function mul(a,b) { const c=Array(16).fill(0); for(let col=0;col<4;col++) for(let row=0;row<4;row++) for(let k=0;k<4;k++) c[col*4+row]+=a[k*4+row]*b[col*4+k]; return c; }
function point(m,v) { return [0,1,2].map(r=>m[r]*v[0]+m[4+r]*v[1]+m[8+r]*v[2]+m[12+r]); }
function local(n) {
  if(n.matrix) return n.matrix;
  const [x,y,z,w]=n.rotation||[0,0,0,1],s=n.scale||[1,1,1],t=n.translation||[0,0,0];
  return [(1-2*y*y-2*z*z)*s[0],(2*x*y+2*z*w)*s[0],(2*x*z-2*y*w)*s[0],0,
    (2*x*y-2*z*w)*s[1],(1-2*x*x-2*z*z)*s[1],(2*y*z+2*x*w)*s[1],0,
    (2*x*z+2*y*w)*s[2],(2*y*z-2*x*w)*s[2],(1-2*x*x-2*y*y)*s[2],0,...t,1];
}
function convert(relative,name,filter) {
 const source=path.join(root,relative),g=JSON.parse(fs.readFileSync(source,'utf8'));
 function uri(u) { if(u.startsWith('data:')) return Buffer.from(u.slice(u.indexOf(',')+1),'base64'); return fs.readFileSync(path.resolve(path.dirname(source),decodeURIComponent(u))); }
 const buffers=g.buffers.map(b=>uri(b.uri));
 function accessor(i) {
   const a=g.accessors[i]; if(a.sparse) throw Error('Sparse accessor unsupported');
   const v=g.bufferViews[a.bufferView],b=buffers[v.buffer],n={SCALAR:1,VEC2:2,VEC3:3,VEC4:4,MAT4:16}[a.type];
   const widths={5120:1,5121:1,5122:2,5123:2,5125:4,5126:4},size=widths[a.componentType];
   const readers={5120:'readInt8',5121:'readUInt8',5122:'readInt16LE',5123:'readUInt16LE',5125:'readUInt32LE',5126:'readFloatLE'};
   return Array.from({length:a.count},(_,row)=>Array.from({length:n},(_,col)=> {
     const off=(v.byteOffset||0)+(a.byteOffset||0)+row*(v.byteStride||n*size)+col*size;
     let value=b[readers[a.componentType]](off);
     if(a.normalized && a.componentType!==5126) { const max={5120:127,5121:255,5122:32767,5123:65535,5125:4294967295}[a.componentType]; value=Math.max(-1,value/max); }
     return value;
   }));
 }
 const parent=g.nodes.map(()=>-1);
 g.nodes.forEach((n,i)=>(n.children||[]).forEach(j=>parent[j]=i));
 const world=[];
 function matrix(i) { if(!world[i]) world[i]=mul(parent[i]<0?ident():matrix(parent[i]),local(g.nodes[i])); return world[i]; }
 const textures=(g.images||[]).map((im,i)=> {
   const filename=name+'_'+i+'.png';
   const data=im.uri?uri(im.uri):buffers[g.bufferViews[im.bufferView].buffer].subarray(g.bufferViews[im.bufferView].byteOffset||0,(g.bufferViews[im.bufferView].byteOffset||0)+g.bufferViews[im.bufferView].byteLength);
   fs.writeFileSync(path.join(output,filename),data); return filename;
 });
 const materials=(g.materials||[{}]).map((m,i)=> {
   const p=m.pbrMetallicRoughness||{},tex=p.baseColorTexture;
   return {name:name+'_Material_'+i,texture:tex?textures[g.textures[tex.index].source]:'',color:p.baseColorFactor||[1,1,1,1]};
 });
 const parts=[];
 g.nodes.forEach((node,ni)=> {
   if(node.mesh===undefined || (filter && !filter(node.name))) return;
   const skin=node.skin===undefined?null:g.skins[node.skin];
   const inverse=skin?accessor(skin.inverseBindMatrices):null;
   g.meshes[node.mesh].primitives.forEach((p,pi)=> {
     if(p.mode!==undefined && p.mode!==4) throw Error('Expected triangles');
     const positions=accessor(p.attributes.POSITION),uv=p.attributes.TEXCOORD_0===undefined?positions.map(()=>[0,0]):accessor(p.attributes.TEXCOORD_0);
     const joints=skin?accessor(p.attributes.JOINTS_0):null,weights=skin?accessor(p.attributes.WEIGHTS_0):null;
     const skinMatrices=skin?skin.joints.map((j,k)=>mul(matrix(j),inverse[k])):null;
     const vertices=positions.map((v,i)=> {
       let result;
       if(skin) { result=[0,0,0]; for(let k=0;k<4;k++) { if(weights[i][k]===0) continue; const pv=point(skinMatrices[joints[i][k]],v); for(let d=0;d<3;d++) result[d]+=pv[d]*weights[i][k]; } }
       else result=point(matrix(ni),v);
       result[2]=-result[2]; return result;
     });
     const triangles=p.indices===undefined?positions.map((_,i)=>i):accessor(p.indices).flat();
     for(let i=0;i<triangles.length;i+=3) [triangles[i+1],triangles[i+2]]=[triangles[i+2],triangles[i+1]];
     if(!vertices.flat().every(Number.isFinite)) throw Error('Non-finite mesh');
     parts.push({name:node.name+'_'+pi,material:p.material||0,vertices:vertices.flat(),uv:uv.map(v=>[v[0],1-v[1]]).flat(),triangles});
   });
 });
 if(!parts.length) throw Error('No geometry: '+name);
 fs.writeFileSync(path.join(output,name+'.json'),JSON.stringify({materials,parts}));
 console.log(name+': '+parts.length+' mesh parts, '+parts.reduce((n,p)=>n+p.vertices.length/3,0)+' vertices');
}
convert('Playable/Source/AK47/source/model.gltf','AK47');
convert('Playable/Source/Hands/source/model.gltf','LeftHand',n=>n.startsWith('Left Arm'));
convert('Playable/Source/Hands/source/model.gltf','RightHand',n=>n.startsWith('Right Arm'));
convert('Playable/Source/Drowned/scene.gltf','Drowned');
const packageFile='C:/Users/Admin/Downloads/Telegram Desktop/citymap.unitypackage';
const tar=zlib.gunzipSync(fs.readFileSync(packageFile)),entries=new Map();
for(let offset=0;offset+512<=tar.length;) {
 const header=tar.subarray(offset,offset+512),name=header.subarray(0,100).toString().split('\0')[0];
 if(!name) break;
 const size=parseInt(header.subarray(124,136).toString().replace(/\0/g,'').trim(),8)||0;
 entries.set(name.replace(/^\.\//,''),tar.subarray(offset+512,offset+512+size));
 offset+=512+Math.ceil(size/512)*512;
}
let count=0;
for(const [name,data] of entries) {
 if(!name.endsWith('/pathname')) continue;
 const assetPath=data.toString('utf8').replace(/\0/g,'').trim();
 if(!assetPath.startsWith('Assets/GameAsset/Model/Map/')) continue;
 const target=path.resolve(root,'..',assetPath),relative=path.relative(root,target);
 if(relative.startsWith('..') || path.isAbsolute(relative)) throw Error('Unsafe package path');
 const base=name.slice(0,-8),payload=entries.get(base+'asset');
 if(!payload || !payload.length || !path.extname(target)) continue;
 if(fs.existsSync(target)) continue; // Never overwrite existing assets or GUIDs.
 fs.mkdirSync(path.dirname(target),{recursive:true}); fs.writeFileSync(target,payload);
 const meta=entries.get(base+'asset.meta'); if(meta) fs.writeFileSync(target+'.meta',meta);
 count++;
}
console.log('City map assets copied preserving supplied metadata: '+count);

