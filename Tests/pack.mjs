// Convert our original Three.js GLBs to shared Unity mesh streams.
import fs from 'node:fs';
import {gunzipSync} from 'node:zlib';
import {GLTFLoader} from 'three/examples/jsm/loaders/GLTFLoader.js';
globalThis.self=globalThis;
globalThis.createImageBitmap=async blob=>({bytes:Buffer.from(await blob.arrayBuffer())});
const src=Array.from({length:7},(_,n)=>fs.readFileSync('Tools/parts/game-'+n+'.js','utf8')).join('\n');
const files=new Map([...src.matchAll(/parts\["([^"]+)"\]="([^"]+)"/g)].map(m=>[m[1],m[2]]));
const plans=JSON.parse(src.slice(src.indexOf('plans={')+6).split('\n}')[0]+'\n}');
const chunks=[],images=[];
// Panels share liveries, so each picture is stored once.
function image(bytes){if(!bytes)return -1;let i=images.findIndex(b=>b.equals(bytes));if(i<0){i=images.length;images.push(bytes)}return i}
function int(n){const b=Buffer.alloc(4);b.writeInt32LE(n);chunks.push(b)}
function floats(a){chunks.push(Buffer.from(new Float32Array(a).buffer))}
for(const name of ['Crusher','Ripper','Magnetron','Firestorm','Titan']){
 for(const slot of ['Drive','Chassis','Left','Right']){
  const part=plans[name][slot];
  const buf=gunzipSync(Buffer.from(files.get(part.file),'base64'));
  const {scene}=await new GLTFLoader().parseAsync(Uint8Array.from(buf).buffer,'');
  scene.updateMatrixWorld(true);
  const groups=[];
  scene.traverse(obj=>{if(obj.isMesh)groups.push(obj)});
  console.log(name,slot,groups.length);
  if(!groups.length)throw Error(part.file);
  floats(part.position);int(groups.length);
  for(const obj of groups){
   const g=obj.geometry.clone().applyMatrix4(obj.matrixWorld);
   const mat=obj.material;
   floats([...mat.color.toArray(),mat.metalness??0,mat.roughness??.7]);int(image(mat.map?.image?.bytes));
   const pos=g.attributes.position,uv=g.attributes.uv;
   int(pos.count);
   const verts=[];
   for(let i=0;i<pos.count;i++)verts.push(-pos.getX(i),pos.getY(i),pos.getZ(i),uv?uv.getX(i):0,uv?1-uv.getY(i):0);
   floats(verts);
   const ix=g.index?Array.from(g.index.array):Array.from({length:pos.count},(_,i)=>i);
   if(obj.matrixWorld.determinant()>0)ix.reverse();
   int(ix.length);chunks.push(Buffer.from(new Int32Array(ix).buffer));
  }
 }
}
fs.mkdirSync('Unity/Assets/Resources',{recursive:true});
const body=chunks.splice(0);
int(images.length);for(const b of images){int(b.length);chunks.push(b)}
fs.writeFileSync('Unity/Assets/Resources/Salvage.bytes',Buffer.concat([...chunks,...body]));
console.log(images.length,'shared images');
