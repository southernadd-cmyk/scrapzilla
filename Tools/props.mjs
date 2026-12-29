// Shrink Poly Haven (CC0) glTF models into one mesh pack for the yard.
// node Tools/props.mjs <raw models dir> <path to meshoptimizer> 
import fs from 'node:fs';
import path from 'node:path';
import {pathToFileURL} from 'node:url';
const [raw,lib]=process.argv.slice(2);
const {MeshoptSimplifier:S}=await import(pathToFileURL(path.resolve(lib,'meshopt_simplifier.module.js')));
await S.ready;
const props=[
 ['barrier','concrete_road_barrier_02',/./,1500],
 ['tyre','old_tyre',/./,800],
 ['rim','rusted_wheel_rim_01',/./,1100],
 ['drumA','Barrel_01',/./,900],
 ['drumB','barrel_03',/./,900],
 ['car','covered_car',/./,4200],
 ['crane','overhead_crane',/./,9000],
 ['flood','flood_lights',/standing_double_a/,3200],
 ['pipeA','modular_industrial_pipes_01',/pipe02$/,400],
 ['pipeB','modular_industrial_pipes_01',/pipe03$/,600],
 ['valve','modular_industrial_pipes_01',/pipe08$/,1200],
 ['compressor','old_military_compressor',/./,7000],
 ['generator','portable_generator',/./,4500],
 ['shutter','rollershutter_door',/rollershutter_door$/,552],
 ['shutterTag','rollershutter_door',/graffiti$/,552],
 ['windowTall','modular_factory_facade',/^window_tall_large_02$/,700],
 ['windowWide','modular_factory_facade',/^window_centered_large_01$/,700],
];
const mul=(a,b)=>{const o=Array(16).fill(0);for(let c=0;c<4;c++)for(let r=0;r<4;r++)for(let k=0;k<4;k++)o[c*4+r]+=a[k*4+r]*b[c*4+k];return o};
function local(n){
 if(n.matrix)return n.matrix;
 const [x,y,z,w]=n.rotation||[0,0,0,1],s=n.scale||[1,1,1],t=n.translation||[0,0,0];
 return[(1-2*(y*y+z*z))*s[0],2*(x*y+z*w)*s[0],2*(x*z-y*w)*s[0],0,2*(x*y-z*w)*s[1],(1-2*(x*x+z*z))*s[1],2*(y*z+x*w)*s[1],0,2*(x*z+y*w)*s[2],2*(y*z-x*w)*s[2],(1-2*(x*x+y*y))*s[2],0,...t,1];
}
const chunks=[],int=n=>{const b=Buffer.alloc(4);b.writeInt32LE(n);chunks.push(b)},str=s=>{const b=Buffer.from(s);int(b.length);chunks.push(b)};
int(props.length);
const textures=new Map();
for(const [name,model,want,budget] of props){
 const dir=path.join(raw,model),g=JSON.parse(fs.readFileSync(path.join(dir,model+'.gltf')));
 const bins=g.buffers.map(b=>fs.readFileSync(path.join(dir,b.uri)));
 const read=i=>{const a=g.accessors[i],v=g.bufferViews[a.bufferView],n={SCALAR:1,VEC2:2,VEC3:3,VEC4:4}[a.type];
  const T={5121:Uint8Array,5123:Uint16Array,5125:Uint32Array,5126:Float32Array}[a.componentType];
  const at=(v.byteOffset||0)+(a.byteOffset||0),z=T.BYTES_PER_ELEMENT;
  if(v.byteStride&&v.byteStride!==n*z)throw Error('stride');
  const b=bins[v.buffer];return new T(b.buffer.slice(b.byteOffset+at,b.byteOffset+at+a.count*n*z));};
 const groups=new Map();
 const walk=(i,m)=>{const n=g.nodes[i],w=mul(m,local(n));
  if(n.mesh!==undefined&&want.test(n.name))for(const p of g.meshes[n.mesh].primitives){
   const mat=g.materials[p.material];if(mat.name.endsWith('_glass'))continue;
   if(!groups.has(mat.name))groups.set(mat.name,{mat,v:[],ix:[]});
   const q=groups.get(mat.name),base=q.v.length/8,P=read(p.attributes.POSITION),N=read(p.attributes.NORMAL),U=read(p.attributes.TEXCOORD_0),I=read(p.indices);
   for(let k=0;k<P.length/3;k++){
    const [x,y,z]=[P[k*3],P[k*3+1],P[k*3+2]],[a,b,c]=[N[k*3],N[k*3+1],N[k*3+2]];
    const at=(r,x,y,z,t)=>w[r]*x+w[4+r]*y+w[8+r]*z+t*w[12+r];
    const nn=[at(0,a,b,c,0),at(1,a,b,c,0),at(2,a,b,c,0)],l=Math.hypot(...nn)||1;
    q.v.push(-at(0,x,y,z,1),at(1,x,y,z,1),at(2,x,y,z,1),-nn[0]/l,nn[1]/l,nn[2]/l,U[k*2],1-U[k*2+1]);}
   for(let k=0;k<I.length;k+=3)q.ix.push(base+I[k],base+I[k+2],base+I[k+1]);}
  for(const c of n.children||[])walk(c,w);};
 for(const r of g.scenes[g.scene||0].nodes)walk(r,[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1]);
 const total=[...groups.values()].reduce((s,q)=>s+q.ix.length/3,0);
 if(!total)throw Error('empty '+name);
 const lo=[1e9,1e9,1e9],hi=[-1e9,-1e9,-1e9];
 for(const q of groups.values())for(let i=0;i<q.v.length;i++){const c=i%8;if(c<3){lo[c]=Math.min(lo[c],q.v[i]);hi[c]=Math.max(hi[c],q.v[i])}}
 const mid=[(lo[0]+hi[0])/2,lo[1],(lo[2]+hi[2])/2];
 str(name);int(groups.size);let kept=0;
 for(const [key,q] of groups){
  const v=new Float32Array(q.v);for(let i=0;i<v.length;i+=8)for(let c=0;c<3;c++)v[i+c]-=mid[c];
  const n=v.length/8,pos=new Float32Array(n*3);
  for(let i=0;i<n;i++){pos.set(v.subarray(i*8,i*8+3),i*3)}
  const goal=Math.max(12,Math.floor(q.ix.length/3*Math.min(1,budget/total)))*3;
  let ix=new Uint32Array(q.ix);
  if(goal<ix.length){
   ix=S.simplify(ix,pos,3,goal,.03)[0];
  }
  const map=new Map(),out=[],oi=ix.map(i=>{if(!map.has(i)){map.set(i,map.size);out.push(...v.subarray(i*8,i*8+8))}return map.get(i)});
  str(key);int(map.size);chunks.push(Buffer.from(new Float32Array(out).buffer));int(oi.length);chunks.push(Buffer.from(new Uint32Array(oi).buffer));
  kept+=oi.length/3;
  const p=q.mat.pbrMetallicRoughness||{},src=t=>path.join(dir,g.images[g.textures[t.index].source].uri);
  textures.set(key,[src(p.baseColorTexture),src(q.mat.normalTexture),src(p.metallicRoughnessTexture)]);
 }
 console.log(name.padEnd(12),total,'->',kept,'size',hi.map((h,i)=>(h-lo[i]).toFixed(2)).join(' x '));
}
fs.writeFileSync('Unity/Assets/Resources/Props.bytes',Buffer.concat(chunks));
fs.writeFileSync(path.join(raw,'textures.json'),JSON.stringify([...textures]));
